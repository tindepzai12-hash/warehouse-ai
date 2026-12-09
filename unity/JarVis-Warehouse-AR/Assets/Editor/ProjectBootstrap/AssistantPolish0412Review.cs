#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using JarVis.Warehouse.Navigation;
using JarVis.Warehouse.UI;
using JarVis.Warehouse.Localization;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
namespace ProjectBootstrap {
public static class AssistantPolish0412Review {
 const BindingFlags F=BindingFlags.Instance|BindingFlags.NonPublic;
 const string Out=@"C:\Users\Windows\Documents\ChatGPT\jarvis\assistant-polish-20261124";
 static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,F).GetValue(o);
 static void Call(object o,string n,params object[] a)=>o.GetType().GetMethod(n,F).Invoke(o,a);
 static void Check(bool b,string m){if(!b)throw new Exception(m);}
 public static void Build(){Run();AndroidBuild.BuildApk();}
 public static void Run(){
  var lang=JarvisLocalization.CurrentLanguage;string theme=PlayerPrefs.GetString("JarVis.Theme","light");
  try {
   foreach(bool dark in new[]{false,true})foreach(bool en in new[]{false,true}){
    PlayerPrefs.SetString("JarVis.Theme",dark?"dark":"light");JarvisLocalization.SetLanguage(en?SupportedLanguage.En:SupportedLanguage.Vi);
    EditorSceneManager.OpenScene(RoompresentVpsBuild.ScenePath);
    var guide=UnityEngine.Object.FindFirstObjectByType<SmallRoomAR>();
    var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.FindAssets("t:TMP_FontAsset").Select(AssetDatabase.GUIDToAssetPath).First(p=>p.Contains("BeVietnamPro Figma SDF")&&!p.Contains("Fallback")));
    Call(guide,"MakeUi",font);
    var canvas=guide.gameObject.scene.GetRootGameObjects().Single(o=>o.name=="Small room guidance").GetComponent<Canvas>();
    var ai=canvas.GetComponentInChildren<RoompresentArAssistant>();var session=UnityEngine.Object.FindFirstObjectByType<ARSession>();
    var pose=guide.mapRoot.localToWorldMatrix;bool enabled=session.enabled;
    ai.OpenChat();Check(Field<RectTransform>(ai,"content").childCount==0,"Intro message still present");
    var record=new RoompresentDeliveryRecord{deliveredB=true};string context=RoompresentArAssistant.TaskContext(record,"C",false);
    Check(context.Contains("B=done,C=pending")&&context.Contains("4714551570610")&&context.Contains("4714551570603")&&context.Contains("LOST; position unknown"),"Task context lost");
    Call(ai,"BeginThinking");string first=Field<TMP_Text>(ai,"chatState").text;Call(ai,"TickThinking",.45f);string second=Field<TMP_Text>(ai,"chatState").text;
    if(!JarVis.Warehouse.UI.PrototypeUi.ReducedMotion)Check(first!=second,"Dots are static");
    foreach(int height in new[]{2400,1920}){
     typeof(Assistant043Review).GetMethod("Render",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{canvas,new Vector2Int(1080,height),Out+"/thinking-"+(dark?"dark":"light")+(en?"-en":"-vi")+"-"+height+".png"});
    }
    Call(ai,"SetStatus","Ready");Call(ai,"TickThinking",.85f);Check(Field<TMP_Text>(ai,"chatState").text=="Ready","Animation overwrote next status");
    Call(ai,"BeginThinking");ai.Close();Check(!Field<bool>(ai,"thinking"),"Close retained thinking");
    Check(guide.mapRoot.localToWorldMatrix==pose&&session.enabled==enabled,"UI changed AR reference/session");
   }
  } finally{PlayerPrefs.SetString("JarVis.Theme",theme);JarvisLocalization.SetLanguage(lang);}
  File.WriteAllText(Out+"/result.txt","PASS: intro hidden; task context retained; animated dots and stop/close lifecycle; unchanged AR session/map transform; VI/EN light/dark captures at two aspects. No live provider or physical tracking test performed.");
  Debug.Log("[AssistantPolish0412] PASS");
 }
}
}
#endif
