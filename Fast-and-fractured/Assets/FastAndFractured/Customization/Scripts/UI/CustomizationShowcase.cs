using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.HighDefinition;

namespace FastAndFractured.Customization
{
    public sealed class CustomizationShowcase : MonoBehaviour
    {
        public const string UI_LAYER = "UI";

        private const float TURN_DEGREES_PER_SECOND = 20f;
        private const float DRAG_DEGREES_PER_PIXEL = 0.4f;
        private const float STICK_DEGREES_PER_SECOND = 180f;
        private const float STICK_ZOOM_PER_SECOND = 1.5f;
        private const float STICK_DEAD_ZONE = 0.2f;
        private const float WHEEL_ZOOM_STEP = 0.15f;
        private const float AUTO_TURN_DELAY = 3f;
        private const float FIT_SPEED = 6f;
        private const float INSTANT_FIT = 1f;
        private const int BOX_CORNERS = 8;
        private const string PIVOT_NAME = "Pivot";
        private const string SNAPSHOT_CAMERA_NAME = "[CustomizationSnapshot]";
        private const float SNAPSHOT_YAW = -35f;
        private const float SNAPSHOT_FIELD_OF_VIEW = 30f;
        private const float SNAPSHOT_MARGIN = 1.2f;
        private const float SNAPSHOT_PITCH = 10f;
        private const int SNAPSHOT_DEPTH = 24;
        private const int SNAPSHOT_WARMUP_RENDERS = 3;

        [SerializeField] private float vehicleLength = 4.2f;
        [SerializeField] private float characterHeight = 3.4f;
        [SerializeField] private float characterLift = 0.8f;
        [SerializeField, Range(0f, 0.9f)] private float maxDolly = 0.6f;
        [SerializeField] private Transform viewPoint;

        private Transform _pivot;
        private GameObject _model;
        private GameObject _modelSource;
        private CustomizationRig _rig;
        private CustomizationCategory _focus;
        private Bounds _vehicleBounds;
        private Bounds _characterBounds;
        private Vector3 _headPoint;
        private bool _hasHead;
        private bool _visible;
        private bool _dragging;
        private float _zoom;
        private float _autoTurnResumeTime;

        #region Lifecycle

        private void Awake()
        {
            _pivot = new GameObject(PIVOT_NAME).transform;
            _pivot.SetParent(transform, false);
        }

        private void LateUpdate()
        {
            if (_model == null || !_visible) return;
            float turn = ReadTurn();
            if (!Mathf.Approximately(turn, 0f)) _autoTurnResumeTime = Time.unscaledTime + AUTO_TURN_DELAY;
            else if (Time.unscaledTime >= _autoTurnResumeTime) turn = TURN_DEGREES_PER_SECOND * Time.unscaledDeltaTime;
            _pivot.Rotate(Vector3.up, turn, Space.Self);
            _zoom = Mathf.Clamp01(_zoom + ReadZoom());
            Fit(1f - Mathf.Exp(-FIT_SPEED * Time.unscaledDeltaTime));
        }

        #endregion

        #region Showing

        public void SetVisible(bool visible)
        {
            _visible = visible;
            _dragging = false;
            _zoom = 0f;
            if (_model != null) _model.SetActive(visible);
        }

        public void Show(GameObject modelPrefab, CustomizationPreset preset)
        {
            bool spawned = modelPrefab != _modelSource;
            if (spawned) Spawn(modelPrefab);
            if (_rig != null) _rig.Apply(preset, PlayerCustomization.Catalog);
            ApplyVisibility();
            Measure();
            if (spawned) Fit(INSTANT_FIT);
        }

        public void Focus(CustomizationCategory category)
        {
            if (_focus == category) return;
            _focus = category;
            _zoom = 0f;
            ApplyVisibility();
        }

        private void Spawn(GameObject modelPrefab)
        {
            if (_model != null) Destroy(_model);
            _modelSource = modelPrefab;
            _model = null;
            _rig = null;
            if (modelPrefab == null) return;
            _model = PreviewModel.Create(modelPrefab, _pivot);
            _model.SetActive(_visible);
            _rig = _model.GetComponentInChildren<CustomizationRig>(true);
        }

        private void ApplyVisibility()
        {
            if (_model == null || _rig == null) return;
            HashSet<Renderer> characterRenderers = CharacterRenderers();
            foreach (Renderer renderer in _model.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = IsShown(characterRenderers.Contains(renderer));
        }

        private bool IsShown(bool isCharacter)
        {
            if (_focus == CustomizationCategory.CHARACTER) return isCharacter;
            if (_focus == CustomizationCategory.VEHICLE) return !isCharacter;
            return true;
        }

        private HashSet<Renderer> CharacterRenderers()
        {
            var renderers = new HashSet<Renderer>();
            foreach (CustomizationRig.SlotRenderers group in _rig.RendererGroups)
                if (group.slot != null && group.slot.Category == CustomizationCategory.CHARACTER && group.renderers != null)
                    renderers.UnionWith(group.renderers);
            foreach (CustomizationAnchor anchor in _model.GetComponentsInChildren<CustomizationAnchor>(true))
                if (anchor.Slot != null && anchor.Slot.Category == CustomizationCategory.CHARACTER)
                    renderers.UnionWith(anchor.GetComponentsInChildren<Renderer>(true));
            return renderers;
        }

        #endregion

        #region Snapshot

        public Texture2D Snapshot(GameObject modelPrefab, CustomizationPreset preset, CustomizationCategory focus, int width, int height)
        {
            CustomizationCategory previousFocus = _focus;
            bool wasVisible = _visible;
            Quaternion rotation = _pivot.localRotation;
            float zoom = _zoom;
            SetVisible(true);
            _focus = focus;
            _zoom = 0f;
            Show(modelPrefab, preset);
            Fit(INSTANT_FIT);
            _pivot.localRotation = Quaternion.Euler(0f, SNAPSHOT_YAW, 0f);

            Texture2D picture = Render(VisibleBounds(), width, height);

            _pivot.localRotation = rotation;
            Focus(previousFocus);
            _zoom = zoom;
            Fit(INSTANT_FIT);
            SetVisible(wasVisible);
            return picture;
        }

        private Texture2D Render(Bounds target, int width, int height)
        {
            var cameraObject = new GameObject(SNAPSHOT_CAMERA_NAME);
            var camera = cameraObject.AddComponent<Camera>();
            DisableCinematicBlur(cameraObject.AddComponent<HDAdditionalCameraData>());
            camera.fieldOfView = SNAPSHOT_FIELD_OF_VIEW;
            camera.cullingMask &= ~(1 << LayerMask.NameToLayer(UI_LAYER));
            float aspect = width / (float)height;
            float halfTan = Mathf.Tan(SNAPSHOT_FIELD_OF_VIEW * 0.5f * Mathf.Deg2Rad);
            float distance = SNAPSHOT_MARGIN * Mathf.Max(target.extents.y / halfTan, Mathf.Max(target.extents.x, target.extents.z) / (halfTan * aspect)) + Mathf.Max(target.extents.x, target.extents.z);
            Quaternion view = Quaternion.LookRotation(-transform.forward) * Quaternion.Euler(SNAPSHOT_PITCH, 0f, 0f);
            cameraObject.transform.SetPositionAndRotation(target.center - view * Vector3.forward * distance, view);

            var texture = new RenderTexture(width, height, SNAPSHOT_DEPTH);
            camera.targetTexture = texture;
            for (int i = 0; i < SNAPSHOT_WARMUP_RENDERS; i++) camera.Render();
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = texture;
            var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            picture.Apply();
            RenderTexture.active = active;
            camera.targetTexture = null;
            texture.Release();
            Destroy(texture);
            Destroy(cameraObject);
            return picture;
        }

        private Bounds VisibleBounds()
        {
            bool found = false;
            var bounds = new Bounds(transform.position, Vector3.zero);
            if (_model == null) return bounds;
            foreach (Renderer renderer in _model.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled || !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                if (found) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                found = true;
            }
            return bounds;
        }

        private static void DisableCinematicBlur(HDAdditionalCameraData data)
        {
            data.customRenderingSettings = true;
            foreach (FrameSettingsField field in new[] { FrameSettingsField.DepthOfField, FrameSettingsField.MotionBlur })
            {
                data.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)field] = true;
                data.renderingPathCustomFrameSettings.SetEnabled(field, false);
            }
        }

        #endregion

        #region Framing

        private void Measure()
        {
            if (_model == null) return;
            Quaternion rotation = _pivot.localRotation;
            Vector3 scale = _pivot.localScale;
            Vector3 offset = _model.transform.localPosition;
            _pivot.localRotation = Quaternion.identity;
            _pivot.localScale = Vector3.one;
            _model.transform.localPosition = Vector3.zero;

            HashSet<Renderer> characterRenderers = _rig != null ? CharacterRenderers() : new HashSet<Renderer>();
            var vehicleRenderers = new List<Renderer>(_model.GetComponentsInChildren<Renderer>(true));
            vehicleRenderers.RemoveAll(characterRenderers.Contains);
            _vehicleBounds = LocalBounds(vehicleRenderers.Count > 0 ? vehicleRenderers : new List<Renderer>(characterRenderers));
            _characterBounds = characterRenderers.Count > 0 ? LocalBounds(characterRenderers) : _vehicleBounds;
            MeasureHead();

            _pivot.localRotation = rotation;
            _pivot.localScale = scale;
            _model.transform.localPosition = offset;
        }

        private void MeasureHead()
        {
            var sum = Vector3.zero;
            int count = 0;
            foreach (CustomizationAnchor anchor in _model.GetComponentsInChildren<CustomizationAnchor>(true))
            {
                if (anchor.Slot == null || anchor.Slot.Category != CustomizationCategory.CHARACTER) continue;
                sum += _pivot.InverseTransformPoint(anchor.transform.position);
                count++;
            }
            _hasHead = count > 0;
            _headPoint = _hasHead ? sum / count : Vector3.zero;
        }

        private Bounds LocalBounds(IEnumerable<Renderer> renderers)
        {
            bool found = false;
            var bounds = new Bounds();
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null || !(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                Bounds world = renderer.bounds;
                for (int corner = 0; corner < BOX_CORNERS; corner++)
                {
                    Vector3 point = world.center + Vector3.Scale(world.extents, new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f));
                    Vector3 local = _pivot.InverseTransformPoint(point);
                    if (found) bounds.Encapsulate(local);
                    else bounds = new Bounds(local, Vector3.zero);
                    found = true;
                }
            }
            return bounds;
        }

        private void Fit(float blend)
        {
            bool character = _focus == CustomizationCategory.CHARACTER;
            Bounds focus = character ? _characterBounds : _vehicleBounds;
            float size = character ? focus.size.y : Mathf.Max(focus.size.x, focus.size.z);
            if (size <= Mathf.Epsilon) return;
            float scale = (character ? characterHeight : vehicleLength) / size;
            float lift = character ? characterLift : 0f;
            Vector3 offset = new Vector3(-focus.center.x, -focus.min.y + lift / scale, -focus.center.z);
            _pivot.localScale = Vector3.Lerp(_pivot.localScale, Vector3.one * scale, blend);
            _model.transform.localPosition = Vector3.Lerp(_model.transform.localPosition, offset, blend);

            float zoomHeight = character && _hasHead ? _headPoint.y : focus.center.y;
            var framed = new Vector3(0f, scale * focus.extents.y + lift, 0f);
            var target = new Vector3(0f, scale * (Mathf.Lerp(focus.center.y, zoomHeight, _zoom) - focus.min.y) + lift, 0f);
            Vector3 dolly = Vector3.Lerp(framed, ViewPointLocal(), _zoom * maxDolly) - target;
            _pivot.localPosition = Vector3.Lerp(_pivot.localPosition, dolly, blend);
        }

        private Vector3 ViewPointLocal()
        {
            Transform view = viewPoint != null ? viewPoint : Camera.main != null ? Camera.main.transform : null;
            return view != null ? transform.InverseTransformPoint(view.position) : Vector3.zero;
        }

        #endregion

        #region Input

        private float ReadTurn()
        {
            float degrees = 0f;
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame) _dragging = !IsPointerOverUi();
                if (!mouse.leftButton.isPressed) _dragging = false;
                if (_dragging) degrees -= mouse.delta.ReadValue().x * DRAG_DEGREES_PER_PIXEL;
            }
            Gamepad pad = Gamepad.current;
            if (pad != null) degrees -= DeadZone(pad.rightStick.ReadValue().x) * STICK_DEGREES_PER_SECOND * Time.unscaledDeltaTime;
            return degrees;
        }

        private float ReadZoom()
        {
            float zoom = 0f;
            Mouse mouse = Mouse.current;
            float wheel = mouse != null && !IsPointerOverUi() ? mouse.scroll.ReadValue().y : 0f;
            if (!Mathf.Approximately(wheel, 0f)) zoom += Mathf.Sign(wheel) * WHEEL_ZOOM_STEP;
            Gamepad pad = Gamepad.current;
            if (pad != null) zoom += DeadZone(pad.rightStick.ReadValue().y) * STICK_ZOOM_PER_SECOND * Time.unscaledDeltaTime;
            return zoom;
        }

        private static float DeadZone(float value) => Mathf.Abs(value) < STICK_DEAD_ZONE ? 0f : value;

        private static bool IsPointerOverUi() => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        #endregion
    }
}
