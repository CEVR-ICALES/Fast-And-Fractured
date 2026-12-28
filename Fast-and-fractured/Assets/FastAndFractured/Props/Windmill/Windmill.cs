using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utilities.Managers.PauseSystem;
namespace FastAndFractured
{
    public class Windmill : MonoBehaviour, IPausable
    {
        [SerializeField] float maxSpeed =10f;
        [SerializeField] float windmillInitialSpeed;
        [SerializeField] float speedIncreasePerSecond = 1;
        private float _currentSpeed;
        [SerializeField, Min(0f)] private float loopVolume = 0.7f;
        //private Utilities.Audio.IAudioVoice _loop;
        [SerializeField] GameObject transformVisual;
        [SerializeField] Vector3 rotationDirection = Vector3.forward;
        private bool _isPaused = false;

        void OnEnable()
        {
            PauseManager.Instance?.RegisterPausable(this);
        }

        void OnDisable()
        {
            PauseManager.Instance?.UnregisterPausable(this);
            //FastAndFractured.GameplayAudio.Stop(ref _loop);
        }

        private void Start()
        {
            _currentSpeed = windmillInitialSpeed;
        }
        void Update()
        {
            if (_isPaused)
            {
                return;
            }
        //if (_loop == null || !_loop.IsAlive) _loop = FastAndFractured.GameplayAudio.StartAttached(FastAndFractured.GameAudioCues.OtherSFXsWindmillSFX, gameObject, loopVolume);
        _currentSpeed = Mathf.Min(_currentSpeed + Time.deltaTime, maxSpeed);
        transformVisual.transform.Rotate(rotationDirection, _currentSpeed,Space.Self);
        }
        public void OnPause()
        {
            _isPaused = true;
        }

        public void OnResume()
        {
            _isPaused = false;
        }
    }
}