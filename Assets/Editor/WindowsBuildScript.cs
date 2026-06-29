using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

// Builds the generated project for Windows x86_64.
public class WindowsBuildScript
{
    [MenuItem("Tools/Build Windows Version")]
    public static void BuildWindows()
    {
        Directory.CreateDirectory("Builds/Windows");
        string[] scenes = { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/GameScene.unity" };
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenes[0], true), new EditorBuildSettingsScene(scenes[1], true) };
        var options = new BuildPlayerOptions { scenes = scenes, locationPathName = "Builds/Windows/Azhar_Racing_Game.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.None };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        UnityEngine.Debug.Log("Windows build result: " + report.summary.result + " at Builds/Windows/Azhar_Racing_Game.exe");
    }
}
