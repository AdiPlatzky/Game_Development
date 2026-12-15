using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The extra garden chores: the chore session and the three chore pictures (sun, chicks, bee).</summary>
public static partial class GardenSceneBuilder
{
    private const string ChoresRoot = "Chores";

    // Where the pictures stand in the world (orthographic camera: width 6, height 8, leaf row near y 0..1).
    // The sun sits on the lawn in front of the garden: in portrait the sky is covered by the speech cards,
    // so a sun in the sky would never be seen. Chicks and bee also sit on the lawn below the leaf piles.
    private static readonly Vector3 SunViewPosition = new Vector3(0f, 0f, 0.6f);
    private static readonly Vector3 ChicksViewPosition = new Vector3(0f, -1.15f, -0.4f);
    private static readonly Vector3 BeeViewPosition = new Vector3(0f, -0.8f, -0.4f);

    // The chore instructions are longer than the wind instructions, so the prompt text gets a little smaller.
    private const int ChorePromptFontSize = 44;
    private const int ChorePromptMaxChars = 26;

    /// <summary>Creates the chore session and the three chore pictures, and wires the HUD scripts to the session.</summary>
    private static void BuildChores(LevelLoader loader, OralMovementDetector detector)
    {
        var scene = EditorSceneManager.GetActiveScene();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == ChoresRoot) Object.DestroyImmediate(root);
        }

        var face = Object.FindFirstObjectByType<FaceLandmarkDetector>(FindObjectsInactive.Include);
        var chores = new GameObject(ChoresRoot).transform;

        var session = new GameObject("Chore session").AddComponent<ChoreSession>();
        session.transform.SetParent(chores, false);
        Set(session, "levelLoader", loader);
        Set(session, "faceDetector", face);
        Set(session, "movementDetector", detector);

        var sun = ChoreViewObject<SunChoreView>(chores, "Sun chore", SunViewPosition, session);
        Set(sun, "sunMaterial", Materials["Sun"]);
        Set(sun, "haloMaterial", Materials["SunHalo"]);
        var sky = Object.FindFirstObjectByType<SkyBodies>(FindObjectsInactive.Include);
        if (sky != null)
        {
            Set(sky, "session", session);
            Set(sun, "sky", sky);
        }

        var chicks = ChoreViewObject<ChicksChoreView>(chores, "Chicks chore", ChicksViewPosition, session);
        Set(chicks, "faceDetector", face);
        Set(chicks, "nestMaterial", Materials["Wood"]);
        Set(chicks, "chickMaterial", Materials["Yellow"]);
        Set(chicks, "beakMaterial", Materials["Beak"]);
        Set(chicks, "mouthMaterial", Materials["Black"]);
        Set(chicks, "eyeMaterial", Materials["Black"]);
        Set(chicks, "berryMaterial", Materials["Red"]);

        var bee = ChoreViewObject<BeeChoreView>(chores, "Bee chore", BeeViewPosition, session);
        Set(bee, "beeBodyMaterial", Materials["Yellow"]);
        Set(bee, "beeStripeMaterial", Materials["Black"]);
        Set(bee, "beeWingMaterial", Materials["White"]);
        Set(bee, "stemMaterial", Materials["Plant"]);
        Set(bee, "leftPetalMaterial", Materials["Pink"]);
        Set(bee, "rightPetalMaterial", Materials["Red"]);
        Set(bee, "flowerCenterMaterial", Materials["Wood"]);

        WireHud(session);
    }

    private static T ChoreViewObject<T>(Transform parent, string name, Vector3 position, ChoreSession session)
        where T : ChoreView
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        var view = go.AddComponent<T>();
        Set(view, "session", session);
        return view;
    }

    /// <summary>The prompt, the manual button and Nechama listen to the session (it is optional for all three).</summary>
    private static void WireHud(ChoreSession session)
    {
        var prompt = Object.FindFirstObjectByType<ExercisePrompt>(FindObjectsInactive.Include);
        if (prompt != null)
        {
            Set(prompt, "choreSession", session);
            var label = new SerializedObject(prompt).FindProperty("label").objectReferenceValue as HebrewLabel;
            if (label != null)
            {
                label.GetComponent<Text>().fontSize = ChorePromptFontSize;
                var serializedLabel = new SerializedObject(label);
                serializedLabel.FindProperty("maxCharsPerLine").intValue = ChorePromptMaxChars;
                serializedLabel.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(label.GetComponent<Text>());
            }
        }

        var manual = Object.FindFirstObjectByType<ManualRepetitionButton>(FindObjectsInactive.Include);
        if (manual != null) Set(manual, "choreSession", session);

        var narrator = Object.FindFirstObjectByType<NarratorView>(FindObjectsInactive.Include);
        if (narrator != null) Set(narrator, "choreSession", session);
    }
}
