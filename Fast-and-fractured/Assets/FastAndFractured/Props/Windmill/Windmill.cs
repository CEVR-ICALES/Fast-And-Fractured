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