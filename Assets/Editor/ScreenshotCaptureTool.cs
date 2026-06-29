using UnityEditor;
using UnityEngine;
using System.Collections;
using System.IO;

// Opens ten generated viewpoints and captures documentation screenshots.
public class ScreenshotCaptureTool : EditorWindow
{
    [MenuItem("Tools/Capture Racing Game Screenshots")]
    public static void CaptureScreenshots()
    {
        Directory.CreateDirectory("Documentation/Screenshots");
        var cam = Camera.main;
        if (!cam) { Debug.LogWarning("Open GameScene first so the generated Main Camera exists."); return; }
        Vector3[] positions = { new Vector3(0,180,-220), new Vector3(0,45,-70), new Vector3(-130,40,-150), new Vector3(0,35,-55), new Vector3(-220,18,-225), new Vector3(-70,25,-50), new Vector3(70,25,55), new Vector3(100,45,35), new Vector3(-220,12,-222), new Vector3(0,0,0) };
        string[] names = { "Terrain", "Valley_Water", "Road", "Bridge", "Car_Setup", "Time_Boxes", "Rocks", "Rain_Zone", "HUD", "Main_Menu" };
        for (int i = 0; i < positions.Length; i++)
        {
            cam.transform.position = positions[i];
            cam.transform.LookAt(Vector3.zero);
            ScreenCapture.CaptureScreenshot("Documentation/Screenshots/" + names[i] + ".png");
        }
        Debug.Log("Screenshot commands queued in Documentation/Screenshots. Use Play Mode or Game View for best results.");
    }
}
