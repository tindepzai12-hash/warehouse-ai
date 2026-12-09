#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JarVis.Warehouse.Backend;
using JarVis.Warehouse.Localization;
using JarVis.Warehouse.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ZXing;

namespace ProjectBootstrap
{
    // Focused review through the already-open Editor; no scene builder or live account.
    [InitializeOnLoad]
    public static class JarvisExperience0414Review
    {
        const string Request="Library/JarvisExperience0414.request";
        public const string Dir="Logs/Jarvis0414";
        public const string Main="Assets/Scenes/JarVisFigmaApp.unity";
        static bool busy;
        static JarvisExperience0414Review(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Mode;}
        static void Mode(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("Experience0414Review",false))
            {SessionState.SetBool("Experience0414Review",false);new GameObject("Jarvis experience review").AddComponent<JarvisExperience0414Runner>();}
        }
        static void Tick()
        {
            if(busy||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode||!File.Exists(Request))return;
            string command=File.ReadAllText(Request).Trim();File.Move(Request,Request+".running-"+DateTime.UtcNow.Ticks);busy=true;
            try
            {
                Directory.CreateDirectory(Dir);
                if(EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("Compilation failed");
                if(SceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Save current scene edits before review/build; nothing was replaced.");
                if(command=="prepare")Prepare();
                else if(command=="review")
                {
                    SessionState.SetString("Experience0414PriorLocale",PlayerPrefs.GetString("JarVis.InterfaceLanguage",""));
                    PlayerPrefs.SetString("JarVis.InterfaceLanguage","vi");
                    EditorSceneManager.OpenScene(Main);SessionState.SetBool("Experience0414Review",true);EditorApplication.isPlaying=true;
                }
                else if(command=="build")Build();
                else if(command=="preview"){EditorSceneManager.OpenScene(Main);EditorApplication.isPlaying=true;}
                else throw new InvalidOperationException("Unknown request");
            }
            catch(Exception e){File.WriteAllText(Dir+"/failure.txt",e.ToString());Debug.LogException(e);}
            finally{busy=false;}
        }
        [MenuItem("Tools/JarVis/Review opening, guide and languages")]
        public static void Review(){File.WriteAllText(Request,"review");}
        static void Prepare()
        {
            Directory.CreateDirectory("Assets/Resources/Guide");
            for(int i=0;i<JarvisUserGuide.Codes.Length;i++)
            {
                const int side=512;var matrix=new MultiFormatWriter().encode(JarvisUserGuide.Codes[i],BarcodeFormat.QR_CODE,side,side);
                var tex=new Texture2D(side,side,TextureFormat.RGB24,false);var pixels=new Color32[side*side];
                try
                {
                    for(int y=0;y<side;y++)for(int x=0;x<side;x++)pixels[y*side+x]=matrix[x,side-1-y]?new Color32(0,0,0,255):new Color32(255,255,255,255);
                    tex.SetPixels32(pixels);tex.Apply();
                    if(ImportedCameraScanner.Decode(pixels,side,side)?.Text!=JarvisUserGuide.Codes[i])throw new Exception("QR roundtrip: "+JarvisUserGuide.Assets[i]);
                    string path="Assets/Resources/Guide/QR-"+JarvisUserGuide.Assets[i]+".png";File.WriteAllBytes(path,tex.EncodeToPNG());AssetDatabase.ImportAsset(path);
                    var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.isReadable=true;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=1024;importer.SaveAndReimport();
                }
                finally{UnityEngine.Object.DestroyImmediate(tex);}
            }
            PlayerSettings.SplashScreen.show=false;PlayerSettings.SplashScreen.showUnityLogo=false;
            PlayerSettings.bundleVersion="0.4.14";PlayerSettings.Android.bundleVersionCode=38;
            AssetDatabase.SaveAssets();File.WriteAllText(Dir+"/prepared.txt","PASS six QR encode/decode; point-filtered lossless textures; Unity splash disabled; version 0.4.14/code38.");
            Debug.Log("[Jarvis0414] PREPARED");
        }
        static void Build()
        {
            if(!File.Exists(Dir+"/result.txt")||!File.ReadAllText(Dir+"/result.txt").StartsWith("PASS"))throw new Exception("Run focused review first.");
            AndroidProjectConfigurator.ApplySettings();
            var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
            if(scenes.Length==0||scenes[0]!=Main)throw new Exception("Main app must remain the first build scene");
            if(PlayerSettings.SplashScreen.show||PlayerSettings.SplashScreen.showUnityLogo)throw new Exception("Unity splash still enabled");
            string output=Path.GetFullPath("Builds/Android/Jarvis-0.4.14.apk");Directory.CreateDirectory(Path.GetDirectoryName(output));
            EditorUserBuildSettings.buildAppBundle=false;PlayerSettings.Android.useCustomKeystore=false;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=scenes,locationPathName=output,target=BuildTarget.Android,targetGroup=BuildTargetGroup.Android,options=BuildOptions.StrictMode|BuildOptions.CompressWithLz4HC});
            File.WriteAllText(Dir+"/build.txt","result="+report.summary.result+"\nerrors="+report.summary.totalErrors+"\nbytes="+report.summary.totalSize+"\nseconds="+report.summary.totalTime.TotalSeconds+"\npath="+output);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("APK build failed");
            Debug.Log("[Jarvis0414] APK READY "+output);
        }
    }
    public sealed class JarvisExperience0414Runner:MonoBehaviour
    {
        readonly List<string> results=new List<string>();bool failed;string oldTheme;int oldSize;
        static readonly string[] GuardFiles={"Assets/Scenes/JarVisFigmaApp.unity","Assets/Scenes/Roompresent_VPS.unity","Assets/Resources/RoompresentCheckedRegistration.json","Assets/JarVis/Scripts/Navigation/SmallRoomAR.cs","Assets/JarVis/Scripts/Navigation/RoompresentDeliveryVerification.cs"};
        void Check(bool ok,string note){results.Add((ok?"PASS ":"FAIL ")+note);failed|=!ok;}
        static string Hash(string path)=>BitConverter.ToString(System.Security.Cryptography.SHA256.Create().ComputeHash(File.ReadAllBytes(path)));
        IEnumerator Start()
        {
            yield return null;yield return null;
            var nav=FindFirstObjectByType<ImportedFigmaNavigation>();var loc=nav.GetComponent<ImportedAppLocalization>();
            var hashes=GuardFiles.Select(Hash).ToArray();oldTheme=PlayerPrefs.GetString("JarVis.Theme","light");oldSize=PlayerPrefs.GetInt("JarVis.TextSize",1);
            Check(nav.CurrentScreen=="126:8","fresh launch enters Home, not serialized login");
            Check(ImportedAppLocalization.IsEnglish,"fresh launch starts English despite saved Vietnamese preference");
            Check(!PlayerSettings.SplashScreen.show&&!PlayerSettings.SplashScreen.showUnityLogo,"Made with Unity disabled");
            Check(!OmsMobileSession.IsReady,"review uses no fabricated session or credentials");
            for(int i=0;i<JarvisUserGuide.Codes.Length;i++)
            {
                var texture=Resources.Load<Texture2D>("Guide/QR-"+JarvisUserGuide.Assets[i]);
                Check(texture!=null&&ImportedCameraScanner.Decode(texture.GetPixels32(),texture.width,texture.height)?.Text==JarvisUserGuide.Codes[i],"bundled QR decodes: "+JarvisUserGuide.Assets[i]);
            }
            var pdf=Resources.Load<TextAsset>("Guide/Jarvis-User-Guide-VI-EN");Check(pdf!=null&&pdf.bytes.Length>1000&&System.Text.Encoding.ASCII.GetString(pdf.bytes,0,4)=="%PDF","bilingual PDF bundled");
            foreach(var lang in new[]{SupportedLanguage.En,SupportedLanguage.Vi})foreach(string theme in new[]{"light","dark"})
            {
                loc.Select(lang);nav.Settings.SelectTheme(theme);PlayerPrefs.SetInt("JarVis.TextSize",1);nav.Home();yield return new WaitForSecondsRealtime(.5f);
                string tag=lang+"-"+theme;
                var home=nav.screens.First(s=>s.id=="126:8").root;var guideButton=home.GetComponentsInChildren<Button>().First(b=>b.name=="Open user guide");
                Check(home.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==(lang==SupportedLanguage.En?"User guide":"Hướng dẫn sử dụng")),tag+" Home guide heading");
                Check(home.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==(lang==SupportedLanguage.En?"Today's tasks":"Nhiệm vụ hôm nay")),tag+" original Today tasks heading restored");
                Check(home.GetComponentsInChildren<RectTransform>().Any(t=>t.name=="Activity streak"&&t.gameObject.activeInHierarchy),tag+" original streak visible");
                var taskCard=home.GetComponentsInChildren<RectTransform>().First(t=>t.name=="Assigned tasks summary");
                var guideCard=home.GetComponentsInChildren<RectTransform>().First(t=>t.name=="User guide summary");
                Check(taskCard.parent==guideCard.parent&&taskCard.GetSiblingIndex()<guideCard.GetSiblingIndex(),tag+" guide follows Today tasks");
                var homeScroll=home.GetComponentInChildren<ScrollRect>();
                homeScroll.verticalNormalizedPosition=0;yield return null;Capture(nav,"Home-bottom-"+tag,1080,2400);homeScroll.verticalNormalizedPosition=1;
                CheckText(home,tag+" Home");Capture(nav,"Home-"+tag,1080,2400);if(theme=="light")Capture(nav,"Home-"+tag+"-alternate",1080,1920);
                guideButton.onClick.Invoke();yield return new WaitForSecondsRealtime(.3f);
                Check(nav.CurrentScreen==JarvisUserGuide.Route,tag+" guide button routes correctly");
                var guide=nav.screens.First(s=>s.id==JarvisUserGuide.Route).root;Check(guide.GetComponent<JarvisUserGuide>()!=null,tag+" native guide owns the route");
                Check(guide.GetComponentsInChildren<RawImage>().Count()==6,tag+" all six codes visible in scroll content");
                Check(guide.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==(lang==SupportedLanguage.En?"Account: admin":"Tài khoản: admin")),tag+" guide account visible");
                Check(guide.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==(lang==SupportedLanguage.En?"Password: 123456":"Mật khẩu: 123456")),tag+" guide password visible");
                guide.GetComponentsInChildren<Button>().First(b=>b.name=="Open employee sign in").onClick.Invoke();yield return null;
                Check(nav.CurrentScreen=="5:36",tag+" employee sign in route opens without submitting credentials");
                nav.Show(JarvisUserGuide.Route,false);yield return null;
                CheckText(guide,tag+" guide");Capture(nav,"Guide-"+tag,1080,2400);
                var scroll=guide.GetComponentInChildren<ScrollRect>();scroll.verticalNormalizedPosition=0;yield return null;Capture(nav,"Guide-bottom-"+tag,1080,2400);scroll.verticalNormalizedPosition=1;
                if(theme=="light")Capture(nav,"Guide-"+tag+"-alternate",1080,1920);
                for(int i=0;i<6;i++)
                {
                    guide.GetComponentsInChildren<Button>().First(b=>b.name=="QR card "+JarvisUserGuide.Assets[i]).onClick.Invoke();yield return null;
                    Check(guide.GetComponentsInChildren<TMP_Text>().Any(t=>t.text==JarvisUserGuide.Codes[i]),tag+" correct enlarged QR "+i);
                    if(i==1)Capture(nav,"QR-A1-"+tag,1080,2400);
                    guide.GetComponentsInChildren<Button>().First(b=>b.name=="Close enlarged QR").onClick.Invoke();yield return null;
                }
                // Native guide labels grow with the existing text-size setting.
                PlayerPrefs.SetInt("JarVis.TextSize",2);yield return new WaitForSecondsRealtime(.4f);CheckText(guide,tag+" guide large text");PlayerPrefs.SetInt("JarVis.TextSize",1);
                foreach(string route in new[]{"prototype:tools","48:244","5:780","5:331","215:2","prototype:transactions","5:1216"})
                {nav.Show(route,false);yield return new WaitForSecondsRealtime(.3f);Check(nav.CurrentScreen==route,tag+" existing feature reachable: "+route);if(theme=="light"&&route!="5:1216")Capture(nav,route.Replace(":","-")+"-"+tag,1080,2400);}
            }
            loc.Select(SupportedLanguage.Vi);nav.Home();yield return new WaitForSecondsRealtime(.3f);
            Check(nav.CurrentScreen=="126:8"&&!ImportedAppLocalization.IsEnglish,"Home return keeps Vietnamese within the same app session");
            for(int i=0;i<GuardFiles.Length;i++)Check(Hash(GuardFiles[i])==hashes[i],"unchanged scene/calibration/tracking: "+Path.GetFileName(GuardFiles[i]));
            nav.Settings.SelectTheme(oldTheme);PlayerPrefs.SetInt("JarVis.TextSize",oldSize);loc.Select(SupportedLanguage.En);
            string prior=SessionState.GetString("Experience0414PriorLocale","");if(prior=="")PlayerPrefs.DeleteKey("JarVis.InterfaceLanguage");else PlayerPrefs.SetString("JarVis.InterfaceLanguage",prior);
            File.WriteAllLines(JarvisExperience0414Review.Dir+"/result.txt",new[]{failed?"FAIL focused review":"PASS focused review"}.Concat(results));
            Debug.Log("[Jarvis0414] REVIEW "+(failed?"FAIL":"PASS"));EditorApplication.isPlaying=false;
        }
        void CheckText(GameObject root,string tag)
        {
            Canvas.ForceUpdateCanvases();
            foreach(var text in root.GetComponentsInChildren<TMP_Text>())
            {if(string.IsNullOrWhiteSpace(text.text)||text.rectTransform.rect.height<=0)continue;text.ForceMeshUpdate();Check(!text.isTextOverflowing,tag+" text fits: "+text.text.Replace("\n"," "));}
        }
        static void Capture(ImportedFigmaNavigation nav,string name,int width,int height)
        {
            var canvas=nav.GetComponent<Canvas>();var camera=FindFirstObjectByType<Camera>();var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;
            var target=new RenderTexture(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;camera.targetTexture=target;
                Canvas.ForceUpdateCanvases();foreach(var view in nav.GetComponentsInChildren<ImportedFigmaViewport>(true))view.Fit();Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(JarvisExperience0414Review.Dir+"/"+name+".png",image.EncodeToPNG());
            }
            finally{RenderTexture.active=oldActive;camera.targetTexture=oldTarget;canvas.renderMode=mode;canvas.worldCamera=oldCamera;UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(target);foreach(var view in nav.GetComponentsInChildren<ImportedFigmaViewport>(true))view.Fit();}
        }
    }
}
#endif
