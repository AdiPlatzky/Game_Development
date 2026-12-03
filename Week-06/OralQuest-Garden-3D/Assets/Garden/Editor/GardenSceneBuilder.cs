using Garden.Runtime;
using Unity.InferenceEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Garden.Editor
{
    /// <summary>
    /// Editor-only. Menu "Garden/Build Scene" creates the assets and the scene Assets/Scenes/Garden.unity,
    /// wires every reference, and adds the scene to the build. Safe to run again.
    /// </summary>
    public static class GardenSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Garden.unity";
        private const string FontPath = "Assets/Garden/Fonts/DavidLibre-Bold.ttf";
        private const float FieldOfView = 58f;
        private const float FarClip = 600f;
        private const float FogDensity = 0.0016f;
        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);

        [MenuItem("Garden/Build Scene")]
        public static void Build()
        {
            GardenAssetBuilder.BuildAll();
            GardenAssetBuilder.EnsureFolder("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureAtmosphere();

            Camera camera = CreateCamera();
            CreateLight();
            CreateEventSystem();
            GardenHud hud = CreateHud();

            GameObject gardener = (GameObject)PrefabUtility.InstantiatePrefab(GardenAssetBuilder.Gardener);
            GameObject bird = (GameObject)PrefabUtility.InstantiatePrefab(GardenAssetBuilder.Bird);
            var follow = camera.GetComponent<FollowCamera>();
            var walker = gardener.AddComponent<GardenerWalker>();
            Set(walker, "followCamera", follow);
            Set(follow, "target", gardener.transform);

            OralMovementDetector oralDetector = CreateFaceTracking();
            var journeyObject = new GameObject("Exercise Journey");
            var chime = journeyObject.AddComponent<ChimePlayer>();
            var journey = journeyObject.AddComponent<ExerciseJourney>();
            Set(journey, "detector", oralDetector);
            Set(journey, "walker", walker);
            Set(journey, "bird", bird.GetComponent<BirdController>());
            Set(journey, "chime", chime);
            Set(journey, "hud", hud);

            var bootstrapObject = new GameObject("Garden Bootstrap");
            var bootstrap = bootstrapObject.AddComponent<GardenBootstrap>();
            var so = new SerializedObject(bootstrap);
            SetArray(so, "layers", GardenAssetBuilder.Layers);
            SetArray(so, "treePrefabs", GardenAssetBuilder.Trees);
            SetArray(so, "bushPrefabs", GardenAssetBuilder.Bushes);
            SetArray(so, "flowerPrefabs", GardenAssetBuilder.Flowers);
            SetArray(so, "rockPrefabs", GardenAssetBuilder.Rocks);
            so.FindProperty("terrainMaterial").objectReferenceValue = GardenAssetBuilder.TerrainMaterial;
            so.FindProperty("gatePrefab").objectReferenceValue = GardenAssetBuilder.Gate;
            so.FindProperty("bedPrefab").objectReferenceValue = GardenAssetBuilder.Bed;
            so.FindProperty("walker").objectReferenceValue = walker;
            so.FindProperty("journey").objectReferenceValue = journey;
            so.FindProperty("followCamera").objectReferenceValue = follow;
            so.FindProperty("bird").objectReferenceValue = bird.GetComponent<BirdController>();
            so.FindProperty("hud").objectReferenceValue = hud;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Garden scene built: " + ScenePath);
        }

        /// <summary>The camera and the face tracking, wired exactly like in OralQuest. The preview and the debug panel are off.</summary>
        private static OralMovementDetector CreateFaceTracking()
        {
            const string models = "Assets/Garden/Models/FaceTracking/";
            var go = new GameObject("Face Tracking");
            var camera = go.AddComponent<DeviceCameraController>();
            SetBool(camera, "showPreview", false);
            var detector = go.AddComponent<FaceLandmarkDetector>();
            Set(detector, "cameraSource", camera);
            Set(detector, "faceDetector", AssetDatabase.LoadAssetAtPath<ModelAsset>(models + "face_detector.onnx"));
            Set(detector, "faceLandmarks", AssetDatabase.LoadAssetAtPath<ModelAsset>(models + "face_landmarks_detector.onnx"));
            Set(detector, "faceBlendshape", AssetDatabase.LoadAssetAtPath<ModelAsset>(models + "face_blendshape.onnx"));
            Set(detector, "anchorsCsv", AssetDatabase.LoadAssetAtPath<TextAsset>(models + "anchors.csv"));
            SetBool(detector, "showMetrics", false);
            var oral = go.AddComponent<OralMovementDetector>();
            Set(oral, "detector", detector);
            return oral;
        }

        private static void ConfigureAtmosphere()
        {
            var sky = new Material(Shader.Find("Skybox/Procedural"));
            sky.SetColor("_SkyTint", GardenAssetBuilder.Hex("#B7CDE6"));
            sky.SetColor("_GroundColor", GardenAssetBuilder.Hex("#E9DDC4"));
            sky.SetFloat("_Exposure", 1.25f);
            sky.SetFloat("_AtmosphereThickness", 0.85f);
            sky.SetFloat("_SunSize", 0.06f);
            AssetDatabase.CreateAsset(sky, GardenAssetBuilder.Root + "/Materials/Sky.mat");
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = GardenAssetBuilder.Hex("#9DB6D0");
            RenderSettings.ambientEquatorColor = GardenAssetBuilder.Hex("#8E9A78");
            RenderSettings.ambientGroundColor = GardenAssetBuilder.Hex("#5E5340");
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = GardenAssetBuilder.Hex("#E3DCC8");
            RenderSettings.fogDensity = FogDensity;
        }

        private static Camera CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.fieldOfView = FieldOfView;
            camera.farClipPlane = FarClip;
            go.AddComponent<AudioListener>();
            go.AddComponent<FollowCamera>();
            return camera;
        }

        private static void CreateLight()
        {
            var go = new GameObject("Sun");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = GardenAssetBuilder.Hex("#FFEFD6");
            light.intensity = 0.95f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.6f;
            go.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.sun = light;
        }

        private static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        // ------------------------------------------------------------ HUD

        private static GardenHud CreateHud()
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            var canvasObject = new GameObject("HUD", typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            Text seed = MakeText(canvasObject.transform, "Seed", font, 44, TextAnchor.LowerLeft, Color.white);
            Place(seed.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(34f, 30f), new Vector2(700f, 70f));

            Image hintPanel = MakePanel(canvasObject.transform, "HintPanel", new Color(0.08f, 0.18f, 0.1f, 0.5f));
            Place(hintPanel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(1600f, 130f));
            Text hint = MakeText(hintPanel.transform, "Hint", font, 36, TextAnchor.MiddleCenter, Color.white);
            Stretch(hint.rectTransform, 16f);

            Text progress = MakeText(canvasObject.transform, "Progress", font, 80, TextAnchor.MiddleCenter, GardenAssetBuilder.Hex("#FFE27A"));
            Place(progress.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(700f, 100f));

            Text prompt = MakeText(canvasObject.transform, "Prompt", font, 68, TextAnchor.MiddleCenter, Color.white);
            Place(prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 200f), new Vector2(1500f, 110f));

            Image doneImage = MakePanel(canvasObject.transform, "DoneButton", GardenAssetBuilder.Hex("#E8A33D"));
            Place(doneImage.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(560f, 140f));
            doneImage.raycastTarget = true;
            var doneButton = doneImage.gameObject.AddComponent<Button>();
            doneButton.targetGraphic = doneImage;
            doneButton.navigation = new Navigation { mode = Navigation.Mode.None };
            Text doneLabel = MakeText(doneImage.transform, "Label", font, 84, TextAnchor.MiddleCenter, Color.white);
            Stretch(doneLabel.rectTransform, 10f);

            Image messagePanel = MakePanel(canvasObject.transform, "MessagePanel", new Color(0.14f, 0.32f, 0.18f, 0.92f));
            Place(messagePanel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200f, 400f));
            Text message = MakeText(messagePanel.transform, "Message", font, 96, TextAnchor.MiddleCenter, GardenAssetBuilder.Hex("#FFE27A"));
            Stretch(message.rectTransform, 30f);

            Image buttonImage = MakePanel(canvasObject.transform, "NewGardenButton", GardenAssetBuilder.Hex("#4E9A57"));
            Place(buttonImage.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-34f, 30f), new Vector2(380f, 100f));
            buttonImage.raycastTarget = true;
            var button = buttonImage.gameObject.AddComponent<Button>();
            button.targetGraphic = buttonImage;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Text label = MakeText(buttonImage.transform, "Label", font, 46, TextAnchor.MiddleCenter, Color.white);
            Stretch(label.rectTransform, 10f);

            var hud = canvasObject.AddComponent<GardenHud>();
            var so = new SerializedObject(hud);
            so.FindProperty("seedText").objectReferenceValue = seed;
            so.FindProperty("hintText").objectReferenceValue = hint;
            so.FindProperty("messageText").objectReferenceValue = message;
            so.FindProperty("messagePanel").objectReferenceValue = messagePanel.gameObject;
            so.FindProperty("newGardenButton").objectReferenceValue = button;
            so.FindProperty("newGardenLabel").objectReferenceValue = label;
            so.FindProperty("progressText").objectReferenceValue = progress;
            so.FindProperty("promptText").objectReferenceValue = prompt;
            so.FindProperty("doneButton").objectReferenceValue = doneButton;
            so.FindProperty("doneLabel").objectReferenceValue = doneLabel;
            so.ApplyModifiedPropertiesWithoutUndo();
            return hud;
        }

        private static Text MakeText(Transform parent, string name, Font font, int size, TextAnchor anchor, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.45f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return text;
        }

        private static Image MakePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect, float margin)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(margin, margin);
            rect.offsetMax = new Vector2(-margin, -margin);
        }

        // ------------------------------------------------------------ serialization helpers

        private static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetArray(SerializedObject so, string field, Object[] values)
        {
            SerializedProperty array = so.FindProperty(field);
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
