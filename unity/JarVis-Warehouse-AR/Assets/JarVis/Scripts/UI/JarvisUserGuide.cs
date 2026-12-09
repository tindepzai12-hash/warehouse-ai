using System;
using System.IO;
using System.Linq;
using JarVis.Warehouse.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JarVis.Warehouse.UI
{
    // Local bilingual instructions and owner-provided review account. No server writes or AR state changes.
    public sealed class JarvisUserGuide : MonoBehaviour
    {
        public const string Route="prototype:guide";
        public static readonly string[] Codes={"4710043004342","4714551570610","4714551570603","JWM:ROOMPRESENT:153613:A","JWM:ROOMPRESENT:153613:B","JWM:ROOMPRESENT:153613:C"};
        public static readonly string[] Assets={"milk","A1","A2","A","B","C"};
        ImportedFigmaNavigation nav;
        TMP_FontAsset font;
        RectTransform page,content;
        ScrollRect scroll;
        string appearance;
        int expanded=-1;
        GameObject overlay;
        bool En=>ImportedAppLocalization.IsEnglish;
        string T(string vi,string en)=>En?en:vi;
        string Name(int i)=>i==0?T("Sữa","Milk"):Assets[i];
        string Role(int i)=>i==0?T("Vị trí B · Số lượng 1","Location B · Quantity 1"):i==1?T("Giao tới B · Số lượng 1","Deliver to B · Quantity 1"):i==2?T("Giao tới C · Số lượng 1","Deliver to C · Quantity 1"):i==3?T("Bàn xuất phát · Căn bản đồ AR","Start table · Align the AR map"):i==4?T("Kệ trái · Điểm giao A1","Left shelf · A1 delivery point"):T("Kệ phải · Điểm giao A2","Right shelf · A2 delivery point");

        public static void Attach(ImportedFigmaNavigation owner)
        {
            var root=JarVisUi.Rect(owner.screens[0].root.transform.parent,"Jarvis user guide",0,0,412,915).gameObject;
            owner.RegisterPrototypeScreen(Route,root);
            var guide=root.AddComponent<JarvisUserGuide>();guide.nav=owner;
            guide.font=owner.screens[0].root.GetComponentInChildren<TMP_Text>(true).font;
        }
        void OnEnable(){if(nav!=null)Build();}
        void Update()
        {
            if(nav==null)return;
            if(appearance!=En.ToString()+nav.Settings.Dark+ImportedSettings.TextScale)Build();
            if(overlay==null)expanded=-1;
        }
        void OnDisable(){CloseCode();}
        void Build()
        {
            float position=scroll!=null?scroll.verticalNormalizedPosition:1;int code=expanded;CloseCode();
            if(page!=null){page.gameObject.SetActive(false);Destroy(page.gameObject);}
            appearance=En.ToString()+nav.Settings.Dark+ImportedSettings.TextScale;
            bool dark=nav.Settings.Dark;
            page=PrototypeUi.Shell(transform,font,T("Hướng dẫn sử dụng","User guide"),dark,nav.Back,()=>nav.Show("prototype:tools"),out content);
            scroll=content.GetComponentInParent<ScrollRect>();
            PrototypeUi.Column(content,12);content.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            var languages=JarVisUi.Rect(content,"Guide language",0,0,366,44);PrototypeUi.Flow(languages,44);
            PrototypeUi.Text(languages,font,T("Ngôn ngữ hướng dẫn","Guide language"),0,8,218,28,13,dark,true);
            Language(languages,"EN",SupportedLanguage.En,226,En);Language(languages,"VI",SupportedLanguage.Vi,298,!En);
            var intro=Block("Guide introduction",116);
            var mascot=JarVisUi.Rect(intro,"Guide mascot",16,17,46,46).gameObject.AddComponent<PrototypeMascot>();mascot.Configure();
            var introTitle=PrototypeUi.Text(intro,font,T("Sẵn sàng cùng Jarvis","Ready to use Jarvis"),76,16,272,28,17,dark,true);Fit(introTitle,15,17);
            var introCopy=PrototypeUi.Text(intro,font,T("Mở các tính năng ngay từ Trang chủ. Bộ QR và hướng dẫn luôn có sẵn tại đây.","Explore the features from Home. Your QR codes and setup instructions are always available here."),76,49,272,56,12,dark,false,true);
            float introHeight=Mathf.Max(56,introCopy.GetPreferredValues(introCopy.text,272,9999).y+3);introCopy.rectTransform.sizeDelta=new Vector2(272,introHeight);intro.GetComponent<LayoutElement>().preferredHeight=intro.GetComponent<LayoutElement>().minHeight=65+introHeight;
            var actions=JarVisUi.Rect(content,"Guide shortcuts",0,0,366,48);PrototypeUi.Flow(actions,48);
            PrototypeUi.Action(actions,font,T("Mở nhiệm vụ","Open tasks"),0,0,177,48,dark,()=>nav.Show("48:244"),true);
            PrototypeUi.Action(actions,font,T("Quét mã","Scan code"),189,0,177,48,dark,()=>nav.Show("5:331"));
            LoginInstructions();
            Heading(T("Bộ 6 mã QR","Your 6 QR codes"));
            TextBlock(T("Bấm mã để phóng to. Dùng bản in hoặc màn hình thứ hai để camera điện thoại quét mã.","Tap a code to enlarge it. Print the QR codes or display them on another screen for the phone camera to scan."),52);
            var grid=JarVisUi.Rect(content,"Guide QR grid",0,0,366,576);PrototypeUi.Flow(grid,576);
            var layout=grid.gameObject.AddComponent<GridLayoutGroup>();layout.constraint=GridLayoutGroup.Constraint.FixedColumnCount;layout.constraintCount=2;layout.cellSize=new Vector2(177,184);layout.spacing=new Vector2(12,12);
            for(int i=0;i<Codes.Length;i++)
            {
                int index=i;var card=PrototypeUi.Panel(grid,"QR card "+Assets[i],0,0,177,184,dark,16);PrototypeUi.Button(card,()=>OpenCode(index));
                QR(card,i,42,12,92);
                var title=PrototypeUi.Text(card,font,Name(i),12,112,153,25,15,dark,true);title.alignment=TextAlignmentOptions.Center;
                var role=PrototypeUi.Text(card,font,Role(i),10,143,157,34,10.5f,dark,false,true);role.alignment=TextAlignmentOptions.Top;
            }
            var pdf=PrototypeUi.Action(content,font,T("Lưu hướng dẫn PDF · VI / EN","Save guide PDF · EN / VI"),0,0,366,48,dark,SavePdf,false,"file");PrototypeUi.Flow((RectTransform)pdf.transform,48);pdf.name="Save bilingual PDF";
            Heading(T("Cách sử dụng","How to use Jarvis"));
            Step("01",T("Chuẩn bị mã và vị trí","Prepare the codes and locations"),T("Đặt QR A tại bàn xuất phát, B ở kệ trái, C ở kệ phải theo bản đồ đã căn. Giữ cố định các mốc khi dùng lại bản căn đã lưu.","Place A at the start table, B at the left shelf and C at the right shelf to match the registered room. Keep the markers fixed when reusing saved alignment."));
            Step("02",T("Quét sản phẩm","Scan the products"),T("Mở Quét mã để đọc sữa, A1 hoặc A2. Mỗi sản phẩm có số lượng 1; sữa ở B. Chọn Quét tiếp để đọc mã khác.","Open Scan code to read Milk, A1 or A2. Each product has a quantity of 1; Milk is at B. Choose Scan next to read another code."));
            Step("03",T("Bắt đầu nhiệm vụ và AR","Start the task and AR"),T("Trong Nhiệm vụ, mở #00001 và bắt đầu. Quét A1, A2 rồi QR A để căn vị trí. Theo đường đi, giao A1 tới B và A2 tới C; xác nhận tại từng điểm. Vị trí hai vở cập nhật khi hoàn thành nhiệm vụ.","In Tasks, open #00001 and start. Scan A1 and A2, then scan A to align the room. Follow the route, deliver A1 to B and A2 to C, and confirm each delivery. Their stock locations update when the task is complete."),160);
            Step("04",T("Hỏi Jarvis và dùng công cụ","Ask Jarvis and use the tools"),T("Có thể mở Jarvis ngay khi dùng AR để hỏi về nhiệm vụ. Từ Công cụ, mở tồn kho, nhập/xuất kho và xuất Excel. AI trực tuyến dùng tài khoản nhân viên đã kết nối.","Open Jarvis while using AR to ask about the task. Tools gives access to inventory, inbound/outbound and Excel export. Online AI uses a connected employee account."));
            TextBlock(T("Reset nhiệm vụ chỉ đặt lại tiến độ giao; giữ bản căn bản đồ. Chỉ quét QR không tự căn được một phòng khác.","Resetting a task clears delivery progress and keeps map alignment. Scanning these QR codes alone does not register a different room."),64);
            Canvas.ForceUpdateCanvases();scroll.verticalNormalizedPosition=position;
            if(code>=0)OpenCode(code);
        }
        void LoginInstructions()
        {
            var block=Block("Guide employee sign in",240);bool dark=nav.Settings.Dark;
            var title=PrototypeUi.Text(block,font,T("Đăng nhập tài khoản nhân viên","Employee sign in"),16,16,334,30,16,dark,true);
            float titleHeight=Mathf.Max(30,title.GetPreferredValues(title.text,334,9999).y+3);title.rectTransform.sizeDelta=new Vector2(334,titleHeight);
            var copy=PrototypeUi.Text(block,font,T("Mở Hồ sơ > Kết nối tài khoản nhân viên, hoặc bấm nút bên dưới. Nhập tài khoản và mật khẩu, rồi chọn Đăng nhập.","Open Profile > Connect employee account, or use the button below. Enter the account and password, then select Sign in."),16,24+titleHeight,334,64,12,dark,false,true);
            float copyHeight=copy.GetPreferredValues(copy.text,334,9999).y+4;copy.rectTransform.sizeDelta=new Vector2(334,copyHeight);
            float y=32+titleHeight+copyHeight;
            var account=PrototypeUi.Text(block,font,T("Tài khoản: admin","Account: admin"),16,y,334,30,15,dark,true);
            float accountHeight=Mathf.Max(30,account.GetPreferredValues(account.text,334,9999).y+3);account.rectTransform.sizeDelta=new Vector2(334,accountHeight);
            y+=accountHeight+4;
            var password=PrototypeUi.Text(block,font,T("Mật khẩu: 123456","Password: 123456"),16,y,334,30,15,dark,true);
            float passwordHeight=Mathf.Max(30,password.GetPreferredValues(password.text,334,9999).y+3);password.rectTransform.sizeDelta=new Vector2(334,passwordHeight);
            y+=passwordHeight+12;
            var button=PrototypeUi.Action(block,font,T("Mở đăng nhập","Open sign in"),16,y,334,48,dark,()=>nav.Show("5:36"),true);button.name="Open employee sign in";
            block.GetComponent<LayoutElement>().preferredHeight=block.GetComponent<LayoutElement>().minHeight=y+64;
        }
        void Language(Transform root,string text,SupportedLanguage lang,float x,bool selected)
        {PrototypeUi.Action(root,font,text,x,0,68,44,nav.Settings.Dark,()=>nav.GetComponent<ImportedAppLocalization>().Select(lang),selected);}
        RectTransform Block(string name,float height)
        {var r=PrototypeUi.Panel(content,name,0,0,366,height,nav.Settings.Dark,18);PrototypeUi.Flow(r,height);return r;}
        void Heading(string text){var t=PrototypeUi.Text(content,font,text,0,0,366,28,18,nav.Settings.Dark,true);PrototypeUi.Flow(t.rectTransform,28);}
        void TextBlock(string text,float height){var t=PrototypeUi.Text(content,font,text,0,0,366,height,12,nav.Settings.Dark,false,true);PrototypeUi.Flow(t.rectTransform,Mathf.Max(height,t.GetPreferredValues(text,366,9999).y+4));}
        static void Fit(TMP_Text text,float min,float max){text.enableAutoSizing=true;text.fontSizeMin=min;text.fontSizeMax=max*ImportedSettings.TextScale;text.textWrappingMode=TextWrappingModes.NoWrap;}
        void Step(string number,string title,string copy,float height=140)
        {
            var block=Block("Guide step "+number,height);
            var badge=PrototypeUi.Panel(block,"Step number",14,14,32,32,nav.Settings.Dark,10,nav.Settings.Dark?"315786":"e4edff","00000000");
            var n=PrototypeUi.Text(badge,font,number,0,0,32,32,12,nav.Settings.Dark,true);n.alignment=TextAlignmentOptions.Center;
            var heading=PrototypeUi.Text(block,font,title,58,16,292,30,14,nav.Settings.Dark,true);
            float titleHeight=Mathf.Max(30,heading.GetPreferredValues(title,292,9999).y+3);heading.rectTransform.sizeDelta=new Vector2(292,titleHeight);
            var body=PrototypeUi.Text(block,font,copy,16,29+titleHeight,334,height-66,12,nav.Settings.Dark,false,true);
            float bodyHeight=body.GetPreferredValues(copy,334,9999).y+4;body.rectTransform.sizeDelta=new Vector2(334,bodyHeight);
            block.GetComponent<LayoutElement>().preferredHeight=block.GetComponent<LayoutElement>().minHeight=Mathf.Max(height,45+titleHeight+bodyHeight);
        }
        static void QR(Transform parent,int i,float x,float y,float size)
        {
            var image=JarVisUi.Rect(parent,"QR "+Assets[i],x,y,size,size).gameObject.AddComponent<RawImage>();
            image.texture=Resources.Load<Texture2D>("Guide/QR-"+Assets[i]);image.color=Color.white;image.raycastTarget=false;
        }
        public void OpenCode(int index)
        {
            CloseCode();expanded=index;
            bool dark=nav.Settings.Dark;
            var veil=PrototypeUi.Panel(transform,"QR enlarged overlay",0,0,412,915,dark,0,"10233caa","00000000");overlay=veil.gameObject;
            veil.GetComponent<Image>().raycastTarget=true;veil.gameObject.AddComponent<PrototypeDialog>();
            var dialog=PrototypeUi.Panel(veil,"QR detail "+Assets[index],23,172,366,548,dark,24);
            PrototypeUi.Text(dialog,font,Name(index),20,18,266,34,22,dark,true);
            var close=PrototypeUi.Action(dialog,font,"",302,12,48,48,dark,CloseCode);close.name="Close enlarged QR";
            UniformUiSurface.Use(close.GetComponent<Image>(),14,PrototypeUi.Hex(dark?"542936":"fff0f2"),PrototypeUi.Hex("f2bdc6"),1,false,false);
            PrototypeUi.Icon(close.transform,"close",14,14,20,PrototypeUi.Hex("d82c3e"));
            QR(dialog,index,18,76,330);
            var payload=PrototypeUi.Text(dialog,font,Codes[index],18,420,330,34,12,dark,true);payload.alignment=TextAlignmentOptions.Center;payload.enableAutoSizing=true;payload.fontSizeMin=10;payload.fontSizeMax=12;
            var role=PrototypeUi.Text(dialog,font,Role(index),18,460,330,30,13,dark);role.alignment=TextAlignmentOptions.Center;
            var note=PrototypeUi.Text(dialog,font,T("Quét mã từ bản in hoặc thiết bị khác.","Scan from a printout or another device."),18,505,330,28,11,dark,false,true);note.alignment=TextAlignmentOptions.Center;
        }
        public void CloseCode(){expanded=-1;if(overlay!=null){overlay.SetActive(false);Destroy(overlay);overlay=null;}}
        void SavePdf()
        {
            try
            {
                var asset=Resources.Load<TextAsset>("Guide/Jarvis-User-Guide-VI-EN");if(asset==null)throw new FileNotFoundException();
                string path=Path.Combine(Application.persistentDataPath,"Jarvis-User-Guide-VI-EN.pdf");File.WriteAllBytes(path,asset.bytes);
#if UNITY_ANDROID && !UNITY_EDITOR
                using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var exporter=new AndroidJavaClass("com.jarvis.warehouse.JarvisExcelDownloads"))
                {string result=exporter.CallStatic<string>("save",activity,path);if(!result.StartsWith("OK:"))throw new IOException(result);path="Download/JarVis/Jarvis-User-Guide-VI-EN.pdf";}
#endif
                nav.Notice(T("Đã lưu PDF: ","PDF saved: ")+path,false,10);
            }
            catch(Exception){nav.Notice(T("Chưa lưu được PDF. Bạn vẫn có thể xem các mã QR ở đây.","Could not save the PDF. You can still view the QR codes here."));}
        }
    }
}
