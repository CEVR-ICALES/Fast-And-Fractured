using DG.Tweening;
using UnityEngine;
using Utilities;
using Utilities.Managers.PauseSystem;

namespace FastAndFractured
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class McChicken : MonoBehaviour, IPausable
    {
        [Header("Launch Settings")]
        [SerializeField] private float launchTime = 1f;
        [SerializeField] private float jumpHeight = 2f;

        [Header("Scaling")]
        [SerializeField] private float finalScaleDuration = 0.5f;
        [SerializeField] private float shrinkDuration = 1.5f;
        private Vector3 _initialScale = Vector3.zero;
        [SerializeField] private Vector3 finalScale = Vector3.one;

        private Collider _mainCollider;

        // state variables
        private bool _hasLanded = false;
        private bool _isjumpTweenPaused = false;
        private bool _isScaleTweenPaused = false;

        // physics references
        private Rigidbody _rb;
        private McChickenMovement _movementHandler;
        private McChickenPhysicsHandler _phyisicsHandler;
        private McChickenVisuals _visualsHandler;

        // movement tracking
        private Vector3 _moveDirection;

        // timers
        private ITimer _climbStartTimer;
        private Tween _jumpTween;
        private Tween _scaleTween;
        private GameObject _creator;
        public GameObject Creator { get => _creator; set => _creator = value; }
        private const int NUMBER_OF_JUMPS = 1;

        private void Awake()
        {
            PauseManager.Instance.RegisterPausable(this);
            _rb = GetComponent<Rigidbody>();
            _mainCollider = GetComponent<Collider>();
            _movementHandler = GetComponent<McChickenMovement>();
            _phyisicsHandler = GetComponent<McChickenPhysicsHandler>();
            _visualsHandler = GetComponent<McChickenVisuals>();
            _mainCollider.enabled = false;
            _rb.isKinematic = true;

            _movementHandler.Initialize(_rb, _phyisicsHandler, _visualsHandler);
            _phyisicsHandler.Initialize(_rb, _movementHandler, _visualsHandler);
            if (!TryGetComponent<ChickenAudioController>(out _)) gameObject.AddComponent<ChickenAudioController>();
        }

        public void InitializeChicken(Vector3 targetPosition, Vector3 direction)
        {
            var audioSettings = AudioPresentationProfile.Load().Abilities;
            var launchSound = GameplayAudio.Play(GameAudioCues.ShootingEventsEggShootSFX, transform.position, audioSettings.ChickenLaunchVolume);
            launchSound?.SetPitch(audioSettings.ChickenLaunchPitch);
            _moveDirection = direction.normalized;
            _rb.freezeRotation = true;
            _jumpTween = transform.DOJump(targetPosition, jumpHeight, NUMBER_OF_JUMPS, launchTime)
               .SetEase(Ease.InSine)
               .OnComplete(Land);
        }

        private void Land()
        {
            if (_hasLanded) return;
            GetComponent<ChickenAudioController>()?.Cry();

            _mainCollider.enabled = true;
            _rb.freezeRotation = false;
            _rb.isKinematic = false;
            _rb.linearVelocity = Vector3.zero;
            _visualsHandler.OnLand();
            _initialScale = transform.localScale;
            _scaleTween = transform.DOScale(finalScale, finalScaleDuration)
                .SetEase(Ease.OutBack)
                .OnComplete(() => _movementHandler.StartMoving(_moveDirection));
        }

        public void KillMcChicken()
        {
            _visualsHandler.OnMakeSmaller();
            _scaleTween = transform.DOScale(_initialScale, shrinkDuration)
               .SetEase(Ease.OutBack)
               .OnComplete(() =>
               {
                   _visualsHandler.OnEnd();
                   Destroy(gameObject);
               });
        }

        private void OnDestroy()
        {
            _jumpTween?.Kill();
            _scaleTween?.Kill();
            _climbStartTimer?.StopTimer();
        }

        public void OnPause()
        {
            if (_jumpTween.IsPlaying())
            {
                _jumpTween.Pause();
                _isjumpTweenPaused = true;
            }
            if(_scaleTween.IsPlaying())
            {
                _scaleTween.Pause();
                _isScaleTweenPaused = true;
            }
        }

        public void OnResume()
        {
            if (_isjumpTweenPaused)
            {
                _isjumpTweenPaused = false;
                _jumpTween.TogglePause();
            }
            if (_isScaleTweenPaused)
            {
                _isScaleTweenPaused = false;
                _scaleTween.TogglePause();
            }
        }
    }

}





