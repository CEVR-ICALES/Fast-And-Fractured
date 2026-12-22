using System.Collections.Generic;
using FastAndFractured.Customization;
using FishNet;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FastAndFractured.Multiplayer
{
    [DefaultExecutionOrder(1000)]
    public sealed class MinimapCarMarker : MonoBehaviour
    {
        private const float CODE_RETRY_SECONDS = 1f;
        private const float MAP_SEARCH_SECONDS = 0.5f;
        private const float ATTACH_CHECK_SECONDS = 0.25f;
        private const float ATTACH_GIVE_UP_SECONDS = 30f;
        private static readonly Vector2 CENTRE = new Vector2(0.5f, 0.5f);

        private static MinimapRenderThrottle s_minimap;
        private static float s_nextMapSearch;

        private Transform _car;
        private NetworkObject _carNob;
        private StatsController _stats;
        private NetworkedStatsController _networked;
        private Image _icon;
        private RectTransform _iconRect;
        private string _shownCode;
        private bool _codeLookedUp;
        private float _nextCodeRefresh;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            s_minimap = null;
            s_nextMapSearch = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            WatchScene(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => WatchScene(scene);

        private static void WatchScene(Scene scene)
        {
            if (!scene.IsValid() || scene.buildIndex == LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX) return;
            var go = new GameObject("[MinimapCarMarkerAttacher]");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.hideFlags = HideFlags.HideInHierarchy;
            go.AddComponent<Attacher>();
        }

        private sealed class Attacher : MonoBehaviour
        {
            private float _next;
            private float _giveUp;

            private void OnEnable() => _giveUp = Time.unscaledTime + ATTACH_GIVE_UP_SECONDS;

            private void Update()
            {
                float now = Time.unscaledTime;
                if (now < _next) return;
                _next = now + ATTACH_CHECK_SECONDS;
                LevelController level = LevelController.ExistingInstance;
                bool ready = level != null && level.LocalPlayer != null && level.InGameCharacters.Count > 0;
                if (ready) AttachAll(level.InGameCharacters);
                if (ready || now > _giveUp) Destroy(gameObject);
            }
        }

        public static void AttachAll(IEnumerable<GameObject> characters)
        {
            if (characters == null) return;
            foreach (GameObject character in characters)
            {
                if (character == null) continue;
                var stats = character.GetComponent<StatsController>();
                if (stats == null) stats = character.GetComponentInChildren<StatsController>(true);
                if (stats == null || stats.GetComponent<MarkerLink>() != null) continue;
                stats.gameObject.AddComponent<MarkerLink>();

                var go = new GameObject($"Minimap marker ({stats.gameObject.name})");
                Scene scene = stats.gameObject.scene;
                if (scene.IsValid() && scene.isLoaded) SceneManager.MoveGameObjectToScene(go, scene);
                go.AddComponent<MinimapCarMarker>().Bind(stats);
            }
        }

        private sealed class MarkerLink : MonoBehaviour { }

        private void Bind(StatsController stats)
        {
            _stats = stats;
            _networked = stats.GetComponent<NetworkedStatsController>();
            if (_networked == null) _networked = stats.GetComponentInParent<NetworkedStatsController>(true);
            _carNob = _networked != null ? _networked.NetworkObject : stats.GetComponentInParent<NetworkObject>(true);
            _car = _carNob != null ? _carNob.transform : stats.transform;
            CreateIcon();
        }

        private void CreateIcon()
        {
            var iconGo = new GameObject("Icon", typeof(RectTransform));
            _iconRect = (RectTransform)iconGo.transform;
            _icon = iconGo.AddComponent<Image>();
            _icon.raycastTarget = false;
            _icon.preserveAspect = true;
            _icon.enabled = false;
            _shownCode = null;
            _codeLookedUp = false;
            _nextCodeRefresh = 0f;
            RefreshIcon();
        }

        private void LateUpdate()
        {
            if (_car == null)
            {
                Destroy(gameObject);
                return;
            }
            if (_iconRect == null) CreateIcon();

            RefreshIcon();

            MinimapRenderThrottle map = LocalMinimap();
            bool show = map != null && map.IconHolder != null && ShouldShow();
            if (show)
            {
                if (_iconRect.parent != map.IconHolder)
                {
                    _iconRect.SetParent(map.IconHolder, false);
                    _iconRect.anchorMin = _iconRect.anchorMax = _iconRect.pivot = CENTRE;
                    _iconRect.sizeDelta = map.IconSize;
                    _iconRect.SetSiblingIndex(map.IconSiblingIndex);
                }

                Transform point = NetworkedSpectatorController.SmoothedPointOf(_car);
                Vector3 position = point != null ? point.position : _car.position;
                map.PlaceIcon(_iconRect, position, _car.eulerAngles.y);
            }

            if (_icon.enabled != show) _icon.enabled = show;
        }

        private void OnDestroy()
        {
            if (_iconRect != null) Destroy(_iconRect.gameObject);
        }

        private static MinimapRenderThrottle LocalMinimap()
        {
            LevelController level = LevelController.ExistingInstance;
            Transform root = level != null && level.LocalPlayer != null ? level.LocalPlayer.transform.root : null;
            if (root == null) return null;

            if (s_minimap != null && s_minimap.IsBound && IsInside(s_minimap.IconHolder, root)) return s_minimap;

            if (Time.unscaledTime < s_nextMapSearch) return null;
            s_nextMapSearch = Time.unscaledTime + MAP_SEARCH_SECONDS;

            foreach (var throttle in FindObjectsByType<MinimapRenderThrottle>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (throttle == null || !throttle.IsBound || throttle.IconHolder == null) continue;
                if (!IsInside(throttle.IconHolder, root)) continue;
                return s_minimap = throttle;
            }
            return null;
        }

        private static bool IsInside(RectTransform rect, Transform root) =>
            rect != null && (rect == root || rect.IsChildOf(root));

        private bool ShouldShow()
        {
            if (_icon == null || _icon.sprite == null) return false;
            if (_networked != null && _networked.IsDead) return false;
            if (!_car.gameObject.activeInHierarchy) return false;

            LevelController level = LevelController.ExistingInstance;
            Transform local = level != null && level.LocalPlayer != null ? level.LocalPlayer.transform : null;
            return !IsLocalCar(_carNob, _car, local);
        }

        private void RefreshIcon()
        {
            if (_icon == null) return;

            string code = ReplicatedCode();
            if (code == null && _codeLookedUp) return;
            if (Time.unscaledTime < _nextCodeRefresh) return;
            _nextCodeRefresh = Time.unscaledTime + CODE_RETRY_SECONDS;

            if (code == null) code = SpawnedCode();
            if (code == null) code = SpectatedHud.CharacterCodeOf(_car, _stats);
            if (string.IsNullOrEmpty(code) || !ResourcesManager.HasInstance) return;

            code = CustomizationSprites.KeyFor(_car.gameObject, code);
            if (code == _shownCode && _icon.sprite != null) { _codeLookedUp = true; return; }
            Sprite sprite = ResourcesManager.Instance.GetResourcesSprite(code);
            if (sprite == null) return;
            _shownCode = code;
            _icon.sprite = sprite;
            _codeLookedUp = true;
        }

        private string ReplicatedCode()
        {
            string code = _networked != null ? _networked.SkinNameCode : null;
            return string.IsNullOrEmpty(code) ? null : code;
        }

        private string SpawnedCode()
        {
            LevelController level = LevelController.ExistingInstance;
            return level != null ? SpawnedCodeFor(_car, level.InGameCharacters, level.InGameCharactersNameCodes) : null;
        }

        public static string SpawnedCodeFor(Transform car, IList<GameObject> characters, IList<string> codes)
        {
            if (car == null || characters == null || codes == null) return null;
            for (int i = 0; i < characters.Count && i < codes.Count; i++)
            {
                GameObject character = characters[i];
                if (character == null || string.IsNullOrEmpty(codes[i])) continue;
                if (CarNameplate.IsSameCar(character.transform, car)) return codes[i];
            }
            return null;
        }

        public static bool IsLocalCar(NetworkObject nob, Transform car, Transform localPlayer)
        {
            if (CarNameplate.IsSameCar(car, localPlayer)) return true;
            if (nob == null) return false;
            if (nob.IsOwner) return true;

            var client = InstanceFinder.ClientManager;
            NetworkConnection local = client != null ? client.Connection : null;
            return local != null && local.IsValid && nob.Owner != null && nob.Owner.ClientId == local.ClientId;
        }
    }
}
