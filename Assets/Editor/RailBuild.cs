using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using System.IO;
public static class RailBuild {
 [MenuItem("Junction/Build Android APK")]
 public static void Build(){
  const string scene="Assets/Junction.unity";
  if(!File.Exists(scene)){
   var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
   var go=new GameObject("Midnight Junction");
   var cam=go.AddComponent<Camera>(); cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.cullingMask=0;
   go.AddComponent<AudioListener>();go.AddComponent<Junction>();
   EditorSceneManager.SaveScene(s,scene);
  }
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
  PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Rail.png")},IconKind.Application);
  PlayerSettings.bundleVersion="1.2";PlayerSettings.Android.bundleVersionCode=3;
  PlayerSettings.productName="Midnight Junction";PlayerSettings.companyName="Night Rail";
  PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.nightrail.midnightjunction");
  PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
  PlayerSettings.allowedAutorotateToPortrait=false;PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
  PlayerSettings.allowedAutorotateToLandscapeLeft=true;PlayerSettings.allowedAutorotateToLandscapeRight=true;
  PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
  PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
  PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
  EditorUserBuildSettings.buildAppBundle=false;
  AssetDatabase.SaveAssets();
  var result=BuildPipeline.BuildPlayer(new[]{scene},System.Environment.GetEnvironmentVariable("JUNCTION_APK")??"MidnightJunction.apk",BuildTarget.Android,BuildOptions.None);
  if(result.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("APK build failed");
 }
}
