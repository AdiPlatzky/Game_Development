using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the camera test screen. It is a development tool and is not put in Build Settings.
/// Menu: OralQuest / Build Jaw Test.
/// </summary>
public static partial class GardenSceneBuilder
{
    private const string JawTestScenePath = "Assets/Scenes/JawTest.unity";

    [MenuItem("OralQuest/Build Jaw Test")]
    public static void BuildJawTestScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, JawTestScenePath);
        FaceLandmarkDetector detector = CopyFaceTracking(scene);
        var cameraSource = Object.FindAnyObjectByType<DeviceCameraController>();
        var serialized = new SerializedObject(cameraSource);
        serialized.FindProperty("showPreview").boolValue = false;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var view = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(0.12f, 0.14f, 0.16f);
        view.gameObject.AddComponent<AudioListener>();

        var runner = new GameObject("JawTest").AddComponent<JawTestRunner>();
        Set(runner, "cameraSource", cameraSource);
        Set(runner, "detector", detector);
        Set(runner, "font", UiFont);
        EditorSceneManager.SaveScene(scene, JawTestScenePath);
    }
}
