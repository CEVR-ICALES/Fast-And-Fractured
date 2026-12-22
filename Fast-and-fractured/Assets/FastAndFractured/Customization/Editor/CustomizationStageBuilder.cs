using System.Collections.Generic;
using Assets.SimpleLocalization.Scripts;
using System.Linq;
using Enums;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FastAndFractured.Customization;

namespace FastAndFractured.EditorTools
{
    public static class CustomizationStageBuilder
    {
        private const string MENU = "Tools/Fast And Fractured/Customization/";
        private const string STAGE_NAME = "CustomizationStage";
        private const string CANVAS_NAME = "Customization_WorldCanvas";
        private const string SCREEN_NAME = "CustomizationScreen";
        private const string CAMERA_NAME = "CustomizationCamera";
        private const string MODEL_POINT_NAME = "ModelPoint";
        private const string VOLUME_NAME = "StageVolume";
        private const string VOLUME_PROFILE_PATH = "Assets/FastAndFractured/Customization/Data/CustomizationStageVolume.asset";
        private const string CAMERA_TEMPLATE = "CharSlectionCamera";
        private const string STYLE_SOURCE = "Char_WorldCanvas";
        private const string BACK_BUTTON_SOURCE = "BackToModes_Btn";
        private const string START_BUTTON = "SelectAndStart_Button";
        private const string QUICK_BUTTON_NAME = "Customize_Button";
        private const string QUICK_BUTTON_KEY = "Customization.Open";
        private const string QUICK_BUTTON_LABEL = "CUSTOMIZE";
        private const string CHARACTER_RIGHT_BUTTON = "CharacterRightArrow_Button";
        private const float QUICK_BUTTON_MIN_FONT_SIZE = 14f;
        private const float QUICK_BUTTON_MAX_FONT_SIZE = 30f;
        private const float QUICK_BUTTON_FRAME_WIDTH = 14f;
        private const float QUICK_BUTTON_LABEL_HEIGHT = 42f;
        private const float QUICK_BUTTON_FADE = 0.1f;
        private static readonly Vector2 QUICK_BUTTON_POSITION = new Vector2(-328f, 532f);
        private static readonly Vector2 QUICK_BUTTON_SIZE = new Vector2(155f, 190f);
        private static readonly Color QUICK_BUTTON_WOOD = new Color(0.42f, 0.26f, 0.13f, 1f);
        private static readonly Color QUICK_BUTTON_HIGHLIGHT = new Color(0.95f, 0.72f, 0.25f, 1f);
        private static readonly Color QUICK_BUTTON_PRESSED = new Color(0.3f, 0.18f, 0.09f, 1f);
        private static readonly Color QUICK_BUTTON_CANVAS = new Color(0.94f, 0.89f, 0.77f, 1f);
        private static readonly Color QUICK_BUTTON_INK = new Color(0.25f, 0.15f, 0.08f, 1f);
        private const float CANVAS_WIDTH = 1920f;
        private const float CANVAS_HEIGHT = 1080f;
        private const float CAMERA_DISTANCE = 9f;
        private const float CAMERA_HEIGHT = 2.4f;
        private const float CANVAS_DISTANCE = 4f;
        private const float VOLUME_SIZE = 8f;
        private const float VOLUME_PRIORITY = 100f;
        private const float FIELD_OF_VIEW = 50f;
        private const float SCREEN_ASPECT = 16f / 9f;
        private static readonly Vector3 DEFAULT_STAGE_POSITION = new Vector3(38f, -0.63f, 34f);
        private static readonly Vector3 MODEL_POINT = new Vector3(3f, 0f, 0f);

        #region Menu

        [MenuItem(MENU + "Build Menu Stage")]
        public static void BuildInActiveScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!Build(scene))
            {
                EditorUtility.DisplayDialog("Customization stage", $"Open the main menu scene first (it needs '{CAMERA_TEMPLATE}').", "OK");
                return;
            }
            Debug.Log("[CustomizationStageBuilder] Built. Save the scene to keep it.");
        }

        public static bool Build(Scene scene)
        {
            var template = Find<CinemachineVirtualCamera>(scene, CAMERA_TEMPLATE);
            if (template == null) return false;

            Undo.SetCurrentGroupName("Build customization stage");
            int group = Undo.GetCurrentGroup();
            Transform previous = Find<Transform>(scene, STAGE_NAME);
            Vector3 position = previous != null ? previous.position : DEFAULT_STAGE_POSITION;
            Quaternion rotation = previous != null ? previous.rotation : Quaternion.identity;
            Remove(scene);

            var stage = new GameObject(STAGE_NAME).transform;
            SceneManager.MoveGameObjectToScene(stage.gameObject, scene);
            stage.SetPositionAndRotation(position, rotation);
            Undo.RegisterCreatedObjectUndo(stage.gameObject, "Customization stage");

            GameObject camera = CreateCamera(template, stage);
            CreateVolume(stage);
            var showcase = CreateModelPoint(stage, camera.transform);
            var canvas = CreateCanvas(stage);
            CreateScreen(scene, canvas, camera, showcase);
            CreateQuickButton(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            Undo.CollapseUndoOperations(group);
            return true;
        }

        public static void Remove(Scene scene)
        {
            Transform stage = Find<Transform>(scene, STAGE_NAME);
            if (stage != null) Undo.DestroyObjectImmediate(stage.gameObject);
            foreach (MenuScreen screen in All<MenuScreen>(scene).Where(s => s.screenType == ScreensType.CUSTOMIZATION).ToList())
                Undo.DestroyObjectImmediate(screen.gameObject);
            foreach (Button quick in All<Button>(scene).Where(b => b.name == QUICK_BUTTON_NAME).ToList())
                Undo.DestroyObjectImmediate(quick.gameObject);
            LinkStartAndArrow(Find<Button>(scene, START_BUTTON), Find<Button>(scene, CHARACTER_RIGHT_BUTTON), null);
        }

        #endregion

        #region Parts

        private static GameObject CreateCamera(CinemachineVirtualCamera template, Transform stage)
        {
            var camera = Object.Instantiate(template.gameObject, stage);
            camera.name = CAMERA_NAME;
            camera.transform.localPosition = new Vector3(0f, CAMERA_HEIGHT, -CAMERA_DISTANCE);
            camera.transform.localRotation = Quaternion.identity;
            var virtualCamera = camera.GetComponent<CinemachineVirtualCamera>();
            virtualCamera.Follow = null;
            virtualCamera.LookAt = null;
            virtualCamera.m_Lens.FieldOfView = FIELD_OF_VIEW;
            camera.SetActive(false);
            return camera;
        }

        private static void CreateVolume(Transform stage)
        {
            var volumeObject = new GameObject(VOLUME_NAME);
            volumeObject.transform.SetParent(stage, false);
            volumeObject.transform.localPosition = new Vector3(0f, CAMERA_HEIGHT, -CAMERA_DISTANCE);
            var box = volumeObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = Vector3.one * VOLUME_SIZE;
            var volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = false;
            volume.priority = VOLUME_PRIORITY;
            volume.sharedProfile = VolumeProfile();
        }

        private static VolumeProfile VolumeProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VOLUME_PROFILE_PATH);
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VOLUME_PROFILE_PATH);
            var motionBlur = profile.Add<MotionBlur>(true);
            motionBlur.intensity.Override(0f);
            var depthOfField = profile.Add<DepthOfField>(true);
            depthOfField.focusMode.Override(DepthOfFieldMode.Off);
            foreach (VolumeComponent component in profile.components)
            {
                component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();
            return profile;
        }

        private static CustomizationShowcase CreateModelPoint(Transform stage, Transform camera)
        {
            var point = new GameObject(MODEL_POINT_NAME).transform;
            point.SetParent(stage, false);
            point.localPosition = MODEL_POINT;
            var showcase = point.gameObject.AddComponent<CustomizationShowcase>();
            var data = new SerializedObject(showcase);
            data.FindProperty("viewPoint").objectReferenceValue = camera;
            data.ApplyModifiedPropertiesWithoutUndo();
            return showcase;
        }

        private static RectTransform CreateCanvas(Transform stage)
        {
            var rect = new GameObject(CANVAS_NAME, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(stage, false);
            rect.gameObject.layer = LayerMask.NameToLayer(CustomizationShowcase.UI_LAYER);
            var canvas = rect.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            rect.gameObject.AddComponent<CanvasScaler>();
            rect.gameObject.AddComponent<GraphicRaycaster>();

            float visibleHeight = 2f * CANVAS_DISTANCE * Mathf.Tan(FIELD_OF_VIEW * 0.5f * Mathf.Deg2Rad);
            rect.sizeDelta = new Vector2(CANVAS_WIDTH, CANVAS_HEIGHT);
            rect.localPosition = new Vector3(0f, CAMERA_HEIGHT, CANVAS_DISTANCE - CAMERA_DISTANCE);
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one * (visibleHeight * SCREEN_ASPECT / CANVAS_WIDTH);
            return rect;
        }

        private static void CreateScreen(Scene scene, RectTransform canvas, GameObject camera, CustomizationShowcase showcase)
        {
            var rect = new GameObject(SCREEN_NAME, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(canvas, false);
            rect.gameObject.layer = canvas.gameObject.layer;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            var menuScreen = rect.gameObject.AddComponent<MenuScreen>();
            menuScreen.screenType = ScreensType.CUSTOMIZATION;
            menuScreen.screenCamera = camera;
            var menuData = new SerializedObject(menuScreen);
            menuData.FindProperty("canvasGroup").objectReferenceValue = group;
            menuData.ApplyModifiedPropertiesWithoutUndo();

            var screen = rect.gameObject.AddComponent<CustomizationScreen>();
            var data = new SerializedObject(screen);
            data.FindProperty("showcase").objectReferenceValue = showcase;
            var style = Find<Canvas>(scene, STYLE_SOURCE);
            var text = style != null ? style.GetComponentInChildren<TMP_Text>(true) : null;
            data.FindProperty("font").objectReferenceValue = text != null ? text.font : null;
            var back = Find<Image>(scene, BACK_BUTTON_SOURCE);
            data.FindProperty("backSprite").objectReferenceValue = back != null ? back.sprite : null;
            data.FindProperty("cards").ClearArray();
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateQuickButton(Scene scene)
        {
            var start = Find<RectTransform>(scene, START_BUTTON);
            CharacterSelectorManager selector = All<CharacterSelectorManager>(scene).FirstOrDefault();
            if (start == null || selector == null) return;

            var frame = new GameObject(QUICK_BUTTON_NAME, typeof(RectTransform)).GetComponent<RectTransform>();
            Undo.RegisterCreatedObjectUndo(frame.gameObject, "Customize button");
            frame.SetParent(start.parent, false);
            frame.gameObject.layer = start.gameObject.layer;
            frame.anchorMin = start.anchorMin;
            frame.anchorMax = start.anchorMax;
            frame.pivot = start.pivot;
            frame.sizeDelta = QUICK_BUTTON_SIZE;
            frame.anchoredPosition3D = new Vector3(QUICK_BUTTON_POSITION.x, QUICK_BUTTON_POSITION.y, start.anchoredPosition3D.z);
            var frameImage = frame.gameObject.AddComponent<Image>();
            frameImage.color = Color.white;

            Image canvas = PaintingLayer(frame, "Canvas", QUICK_BUTTON_CANVAS, QUICK_BUTTON_FRAME_WIDTH, QUICK_BUTTON_FRAME_WIDTH);
            Image portrait = PaintingLayer((RectTransform)canvas.transform, "Portrait", Color.white, QUICK_BUTTON_FRAME_WIDTH, QUICK_BUTTON_LABEL_HEIGHT);
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;
            portrait.sprite = selector.charIcon != null ? selector.charIcon.sprite : null;

            var label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.transform.SetParent(canvas.transform, false);
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = new Vector2(1f, 0f);
            labelRect.pivot = new Vector2(0.5f, 0f);
            labelRect.sizeDelta = new Vector2(-QUICK_BUTTON_FRAME_WIDTH, QUICK_BUTTON_LABEL_HEIGHT);
            TMP_Text startLabel = start.GetComponentInChildren<TMP_Text>(true);
            if (startLabel != null) label.font = startLabel.font;
            label.text = QUICK_BUTTON_LABEL;
            label.color = QUICK_BUTTON_INK;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = QUICK_BUTTON_MIN_FONT_SIZE;
            label.fontSizeMax = QUICK_BUTTON_MAX_FONT_SIZE;
            label.raycastTarget = false;
            label.gameObject.AddComponent<LocalizedText>().LocalizationKey = QUICK_BUTTON_KEY;

            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = frameImage;
            button.colors = new ColorBlock
            {
                normalColor = QUICK_BUTTON_WOOD,
                highlightedColor = QUICK_BUTTON_HIGHLIGHT,
                selectedColor = QUICK_BUTTON_HIGHLIGHT,
                pressedColor = QUICK_BUTTON_PRESSED,
                disabledColor = QUICK_BUTTON_WOOD,
                colorMultiplier = 1f,
                fadeDuration = QUICK_BUTTON_FADE,
            };
            UnityEventTools.AddPersistentListener(button.onClick, selector.OpenCustomization);
            LinkNavigation(scene, button, start.GetComponent<Button>());

            var selectorData = new SerializedObject(selector);
            selectorData.FindProperty("customizationPortrait").objectReferenceValue = portrait;
            selectorData.ApplyModifiedProperties();
        }

        private static Image PaintingLayer(RectTransform parent, string name, Color color, float sideInset, float bottomInset)
        {
            var layer = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            layer.SetParent(parent, false);
            layer.anchorMin = Vector2.zero;
            layer.anchorMax = Vector2.one;
            layer.offsetMin = new Vector2(sideInset, bottomInset);
            layer.offsetMax = new Vector2(-sideInset, -sideInset);
            var image = layer.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static void LinkNavigation(Scene scene, Button quick, Button start)
        {
            Button characterRight = Find<Button>(scene, CHARACTER_RIGHT_BUTTON);
            quick.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = characterRight, selectOnDown = start };
            LinkStartAndArrow(start, characterRight, quick);
        }

        private static void LinkStartAndArrow(Selectable start, Selectable characterRight, Selectable between)
        {
            if (start != null)
            {
                Undo.RecordObject(start, "Navigation");
                Navigation navigation = start.navigation;
                navigation.selectOnUp = between != null ? between : characterRight;
                start.navigation = navigation;
            }
            if (characterRight != null)
            {
                Undo.RecordObject(characterRight, "Navigation");
                Navigation navigation = characterRight.navigation;
                navigation.selectOnRight = between != null ? between : start;
                characterRight.navigation = navigation;
            }
        }

        #endregion

        #region Scene queries

        private static T Find<T>(Scene scene, string name) where T : Component =>
            All<T>(scene).FirstOrDefault(c => c.name == name);

        private static IEnumerable<T> All<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

        #endregion
    }
}
