using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class BuildWeb {
 public static void Build(){
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 EditorSceneManager.SaveScene(scene,"Assets/Main.unity");
 PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
 var report=BuildPipeline.BuildPlayer(new[]{"Assets/Main.unity"},"WebGL",BuildTarget.WebGL,BuildOptions.None);
 if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) throw new System.Exception("WebGL build failed");
 }
}
