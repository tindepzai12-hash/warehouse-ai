#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using JarVis.Warehouse.Backend;
using JarVis.Warehouse.UI;
using JarVis.Warehouse.Localization;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ProjectBootstrap {
public static class InventoryAi0413Review {
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 const string Out=@"C:\Users\Windows\Documents\ChatGPT\jarvis\inventory-ai-20261125";
 [Serializable] class Body{public string message;public Img[] images;}
 [Serializable] class Img{public string mimeType,data;}
 static void Check(bool b,string m){if(!b)throw new Exception(m);}
 public static void Build(){Run();AndroidBuild.BuildApk();}
 public static void Run(){
  var lang=JarvisLocalization.CurrentLanguage;string theme=PlayerPrefs.GetString("JarVis.Theme","light");
  var state=typeof(RoompresentDeliveryMission).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);var old=state.GetValue(null);
  var chat=typeof(OmsMobileApi).GetMethod("ChatJson",BindingFlags.Static|BindingFlags.NonPublic);
  try{
   foreach(bool complete in new[]{false,true}){
    state.SetValue(null,new RoompresentDeliveryRecord{accepted=true,deliveredB=complete,deliveredC=complete});
    foreach(bool en in new[]{false,true}){
     JarvisLocalization.SetLanguage(en?SupportedLanguage.En:SupportedLanguage.Vi);
     string q=en?"Can you check inventory for this milk?":"Kiểm tra tồn kho sữa này giúp tôi";
     foreach(string code in new string[]{null,"4710043004342","4714551570610","4714551570603"}){
      foreach(byte[] photo in new byte[][]{null,new byte[]{1,2,3}}){
       var body=JsonUtility.FromJson<Body>((string)chat.Invoke(null,new object[]{q,photo,code}));
       Check(body.message.Length<=1000,"Context exceeds API limit");Check(body.message.Contains("stockQuantity=1"),"Stock missing");
       Check(body.message.StartsWith(q),"User transcript changed");
       if(code==null){Check(body.message.Contains("4710043004342")&&body.message.Contains("4714551570610")&&body.message.Contains("4714551570603"),"Catalogue snapshot incomplete");Check(!body.message.Contains("Exact barcode match="),"Unverified image treated as exact match");}
       else Check(body.message.Contains("location="+JarvisLocalCatalogue.Location(JarvisLocalCatalogue.Find(code),en)),"Location disagrees with Inventory");
       Check(body.images.Length==(photo==null?0:1),"Image attachment lost");
      }
     }
    }
   }
   string api=File.ReadAllText("Assets/JarVis/Scripts/Backend/OmsMobileApi.cs");
   Check(api.Contains("ChatJson(transcript,jpeg,verifiedBarcode)")&&api.Contains("yield return DecodeCataloguePhoto(jpeg"),"Voice path missing actual photo decode/context");
   string assistant=File.ReadAllText("Assets/JarVis/Scripts/Navigation/RoompresentArAssistant.cs");Check(!assistant.Contains("This is a reference,")&&!assistant.Contains("Đây là sơ đồ tham khảo"),"Map caption remains");
   // The owner approved the preview. Validate the runtime badge without saving scenes/data.
   foreach(bool dark in new[]{false,true}){
    JarvisLocalization.SetLanguage(SupportedLanguage.En);PlayerPrefs.SetString("JarVis.Theme",dark?"dark":"light");
    EditorSceneManager.OpenScene("Assets/Scenes/JarVisFigmaApp.unity");
    var nav=UnityEngine.Object.FindFirstObjectByType<ImportedFigmaNavigation>(FindObjectsInactive.Include);nav.Initialize();
    var settings=nav.gameObject.AddComponent<ImportedSettings>();typeof(ImportedSettings).GetField("nav",F).SetValue(settings,nav);typeof(ImportedSettings).GetField("font",F).SetValue(settings,nav.GetComponentInChildren<TMP_Text>(true).font);typeof(ImportedFigmaNavigation).GetField("<Settings>k__BackingField",F).SetValue(nav,settings);
    state.SetValue(null,new RoompresentDeliveryRecord{accepted=true});nav.Show("48:244",false);
    var root=nav.screens.Single(s=>s.id=="48:244").root;var list=root.GetComponent<ImportedWarehouseLists>()??root.AddComponent<ImportedWarehouseLists>();list.Configure(nav,true);
    var card=root.GetComponentsInChildren<RectTransform>(true).Single(r=>r.name=="Roompresent two deliveries"&&r.gameObject.activeInHierarchy);
    var font=card.GetComponentInChildren<TMP_Text>().font;
    Check(card.GetComponentsInChildren<TMP_Text>().Any(t=>t.text=="Working"&&t.transform.parent.name=="Mission working badge"),"Approved runtime badge missing");
    foreach(bool en in new[]{true,false})foreach(int progress in new[]{0,1,2}){
     JarvisLocalization.SetLanguage(en?SupportedLanguage.En:SupportedLanguage.Vi);
     state.SetValue(null,new RoompresentDeliveryRecord{accepted=progress>0,deliveredB=progress==2,deliveredC=progress==2});
     var test=new GameObject("Status lifecycle review",typeof(RectTransform));
     try{RoompresentDeliveryMission.Card(test.transform,font,nav,0);var badges=test.GetComponentsInChildren<RectTransform>().Where(t=>t.name=="Mission working badge").ToArray();Check(badges.Length==(progress==1?1:0),"Working shown outside active mission");if(progress==1){var text=badges[0].GetComponentInChildren<TMP_Text>();Check(text.text==(en?"Working":"Đang làm"),"Badge locale");text.ForceMeshUpdate();Check(!text.isTextOverflowing,"Badge text clipped");}}
     finally{UnityEngine.Object.DestroyImmediate(test);}
    }
    JarvisLocalization.SetLanguage(SupportedLanguage.En);state.SetValue(null,new RoompresentDeliveryRecord{accepted=true});
    typeof(RoomFloorplan049Review).GetMethod("Capture",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{nav.GetComponentInParent<Canvas>(),1080,1920,Out+"/mission-working-FINAL-"+(dark?"dark":"light")+".png"});
   }
  }finally{state.SetValue(null,old);JarvisLocalization.SetLanguage(lang);PlayerPrefs.SetString("JarVis.Theme",theme);}
  File.WriteAllText(Out+"/result.txt","PASS: shared Inventory context in text/image/voice payload; count1 for three products; exact/unknown identity distinguished; locations follow mission completion; transcript and photo preserved; <=1000 chars VI/EN. Map caption removed. Approved runtime Working badge checked in VI/EN, light/dark and all 3 lifecycle states. Live generated answer not verified.");
  Debug.Log("[InventoryAi0413] PASS");
 }
}
}
#endif
