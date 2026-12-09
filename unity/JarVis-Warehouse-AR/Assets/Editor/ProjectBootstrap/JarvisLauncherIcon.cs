#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Android;
using UnityEngine;
namespace ProjectBootstrap {
public static class JarvisLauncherIcon {
 const string Folder="Assets/JarVis/Art/Launcher";
 public static void Apply(){
  Directory.CreateDirectory(Folder);
  var source=new Texture2D(2,2,TextureFormat.RGBA32,false);
  if(!source.LoadImage(File.ReadAllBytes(Folder+"/JarvisMascot-v2.png")))throw new Exception("Launcher source could not be read");
  int left=source.width,right=0,bottom=source.height,top=0;
  for(int y=0;y<source.height;y++)for(int x=0;x<source.width;x++)if(source.GetPixel(x,y).a>.1f){left=Math.Min(left,x);right=Math.Max(right,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);}
  if(right<=left||top<=bottom)throw new Exception("Launcher has no visible mascot");
  var bg=new Texture2D(512,512,TextureFormat.RGBA32,false);var foreground=new Texture2D(512,512,TextureFormat.RGBA32,false);var flat=new Texture2D(512,512,TextureFormat.RGBA32,false);
  float width=right-left+1,height=top-bottom+1;
  Color Sample(int x,int y,float fraction){float scale=Math.Min(512*fraction/width,512*fraction/height);float sx=(x+.5f-256)/scale+left+width/2,sy=(y+.5f-256)/scale+bottom+height/2;return sx<left||sx>right||sy<bottom||sy>top?Color.clear:source.GetPixelBilinear(sx/source.width,sy/source.height);}
  for(int y=0;y<512;y++)for(int x=0;x<512;x++){
   float radius=Mathf.Clamp01(Vector2.Distance(new Vector2(x,y),new Vector2(220,310))/410);
   Color paper=Color.Lerp(new Color(.975f,.983f,1,1),new Color(.81f,.86f,.98f,1),radius*.7f);bg.SetPixel(x,y,paper);
   foreground.SetPixel(x,y,Sample(x,y,.58f));Color logo=Sample(x,y,.82f);flat.SetPixel(x,y,Color.Lerp(paper,new Color(logo.r,logo.g,logo.b,1),logo.a));
  }
  File.WriteAllBytes(Folder+"/Background.png",bg.EncodeToPNG());File.WriteAllBytes(Folder+"/Foreground.png",foreground.EncodeToPNG());File.WriteAllBytes(Folder+"/Jarvis.png",flat.EncodeToPNG());
  UnityEngine.Object.DestroyImmediate(source);UnityEngine.Object.DestroyImmediate(bg);UnityEngine.Object.DestroyImmediate(foreground);UnityEngine.Object.DestroyImmediate(flat);
  foreach(string name in new[]{"Background","Foreground","Jarvis"}){string path=Folder+"/"+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.SaveAndReimport();}
  var background=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/Background.png");var front=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/Foreground.png");var legacy=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"/Jarvis.png");
  foreach(var kind in new[]{AndroidPlatformIconKind.Adaptive,AndroidPlatformIconKind.Legacy,AndroidPlatformIconKind.Round}){
   var icons=PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android,kind);
   foreach(var icon in icons){if(kind==AndroidPlatformIconKind.Adaptive)icon.SetTextures(background,front);else icon.SetTextures(legacy);}
   PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android,kind,icons);
  }
 }
}
}
#endif
