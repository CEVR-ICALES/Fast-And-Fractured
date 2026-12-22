using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Utilities;
using Enums;
using Utilities.Managers.PauseSystem;
namespace FastAndFractured
{
    public class ChickenBrain : MonoBehaviour, IPausable
    {
        private enum FlightPhase
        {
            None,
            Ascending,
            Horizontal,
            RotatingToOriginal,
            Descending
        }

        private bool _isIdle = true;
        public bool IsIdle { get => _isIdle; }
        private bool _isJumping = false;
        public bool IsJumping { get => _isJumping; }
        private bool _isLayingEgg = false;
        public bool IsLayingEgg { get => _isLayingEgg; }
        private bool _isWarning = false;
        public bool IsWarning { get => _isWarning; }
        private bool _isRunning = false;
        public bool IsRunning { get => _isRunning; }
        private bool _isFlying = false;
        public bool IsFlying { get => _isFlying; }
        private float _currentIdleTime = 0f;
        public float cooldownTime = 15f;
        [SerializeField, Range(0f, 1f)] private float chanceOfEgg = 0.6f;
        [SerializeField, Range(0f, 1f)] private float chanceOfJump = 0.3f;
        [SerializeField, Range(0f, 1f)] private float chanceOfWarning = 0.1f;
        public float WarningTime = 5f;
        public float RunningSpeed = 100f;
        public float FlyingSpeed = 60f;
        public Pooltype pooltypeMegaChickenEgg;
        public GameObject[] eggSpawnPoints;
        public GameObject particleSystem;
        public GameObject decalChickenAss;
        public GameObject decalChickenRun;
        public Animator Animator { get => _animator; }
        private Animator _animator;
        private bool _isPaused = false;
        private bool _hasEggBeenLayed = false;
        private Rigidbody _rigidbody;
        private Vector3 _runDirection;
        private float _verticalVelocity;
        private float _groundHeightOffset;
        private float _lastGroundHeight;
        private float _fallingTime;
        private bool _hasStartedRunning;
        private FlightPhase _flightPhase;
        private float _flightTargetHeight;
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
        private float _currentWarningTime = 0f;
        private float _randomRotation = 0f;
        private const int MAX_SPAWNING_EGGS_AT_ONCE = 4;
        private const float ANIMATION_TIME_UNTIL_CHANGE_TO_IDLE = 0.95f;
        private const float ANIMATION_TIME_UNTIL_LAYING_EGG = 0.5f;
        private const string JUMP_ANIMATION_NAME = "Jump";
        private const string EGG_ANIMATION_NAME = "LayEgg";
        private const string BOOL_JUMPING_NAME = "IsJumping";
        private const string BOOL_EGG_NAME = "IsLayingEgg";
        private const string BOOL_WARNING_NAME = "IsWarning";
        private const string BOOL_RUNNING_NAME = "IsRunning";
        private const string BOOL_FLYING_NAME = "IsFlying";
        private const string CHARACTER_TAG = "Characters";
        private const float ROTATION_SPEED = 90f;
        private const float ROTATION_COMPLETION_ANGLE = 0.1f;
        private const float GROUND_SAMPLE_DISTANCE = 10f;
        private const float GROUND_HORIZONTAL_TOLERANCE = 0.5f;
        private const float FALL_GRAVITY_MULTIPLIER = 4f;
        private const float FALLING_TIME_UNTIL_FLYING = 4f;
        private const float FLIGHT_HEIGHT = 100f;
        private const float FLYING_ROTATION_SPEED = 180f;
        [Header("Push related")]
        [SerializeField] private float applyForceYOffset = 1f;
        [SerializeField] private ForceMode forceMode = ForceMode.Force;
        [SerializeField, Range(0f, 100f)] private float forceMultiplier = 50f;

        void OnEnable()
        {
            PauseManager.Instance?.RegisterPausable(this);
        }
        void Start()
        {
            _animator = GetComponent<Animator>();
            _rigidbody = GetComponent<Rigidbody>();
            _originalPosition = transform.position;
            _originalRotation = transform.rotation;
            particleSystem.SetActive(false);
            _lastGroundHeight = transform.position.y;
            decalChickenAss.SetActive(false);
            decalChickenRun.SetActive(false);

            NavMeshHit groundHit;
            if (NavMesh.SamplePosition(transform.position, out groundHit, GROUND_SAMPLE_DISTANCE, NavMesh.AllAreas))
            {
                _groundHeightOffset = transform.position.y - groundHit.position.y;
                _lastGroundHeight = groundHit.position.y;
            }
        }

        void Update()
        {
            if (_isPaused)
            {
                return;
            }
            if (_isIdle)
            {
                GetRandomAction();
            }
        }

        void FixedUpdate()
        {
            if (_isPaused)
            {
                return;
            }
            if (_flightPhase != FlightPhase.None)
            {
                UpdateFlight();
                return;
            }
            if (_hasStartedRunning)
            {
                RunningMovement();
            }

        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!_isRunning || collision.contactCount == 0)
            {
                return;
            }

            GameObject hitObject = collision.gameObject;
            PhysicsBehaviour otherPhysicsBehaviour = hitObject.GetComponentInParent<PhysicsBehaviour>();
            if (otherPhysicsBehaviour == null
                || (!hitObject.CompareTag(CHARACTER_TAG) && !otherPhysicsBehaviour.transform.root.CompareTag(CHARACTER_TAG)))
            {
                return;
            }

            PushCharacter(collision, otherPhysicsBehaviour);
        }

        private void PushCharacter(Collision collision, PhysicsBehaviour otherPhysicsBehaviour)
        {
            if (otherPhysicsBehaviour.CarImpactHandler.CheckForModifiedCarState() == ModifiedCarState.JOSEFINO_INVULNERABLE)
            {
                otherPhysicsBehaviour.CarImpactHandler.OnHasBeenPushed(otherPhysicsBehaviour);
                return;
            }

            otherPhysicsBehaviour.CancelDash();
            StatsController otherStats = otherPhysicsBehaviour.StatsController;
            float otherCarEnduranceFactor = otherStats.Endurance / otherStats.MaxEndurance;
            float otherCarWeight = otherStats.Weight;
            float otherCarEnduranceImportance = otherStats.EnduranceImportanceWhenColliding;
            float forceToApply = forceMultiplier * otherPhysicsBehaviour.CalculateForceToApplyToOtherCar(
                otherCarEnduranceFactor,
                otherCarWeight,
                otherCarEnduranceImportance);

            ContactPoint contact = collision.GetContact(0);
            Vector3 direction = Vector3.ProjectOnPlane(
                otherPhysicsBehaviour.transform.position - _rigidbody.position,
                Vector3.up);
            if (direction.sqrMagnitude <= 0.0001f)
            {
                direction = _runDirection;
            }
            direction = (direction.normalized + Vector3.up * applyForceYOffset).normalized;

            if (!otherPhysicsBehaviour.HasBeenPushed)
            {
                otherPhysicsBehaviour.ApplyForce(direction, contact.point, forceToApply, forceMode);
                otherPhysicsBehaviour.CarImpactHandler.OnHasBeenPushed(otherPhysicsBehaviour);
            }
        }

        
        public void GetRandomAction()
        {
            _currentIdleTime += Time.deltaTime;
            if (_currentIdleTime >= cooldownTime)
            {
                _isIdle = false;
                _currentIdleTime = 0f;
                float totalChance = chanceOfEgg + chanceOfJump + chanceOfWarning;
                if (totalChance < 1.0f)
                {
                    chanceOfEgg += 1.0f - totalChance;
                }
                else if (totalChance > 1.0f)
                {
                    chanceOfEgg /= totalChance;
                    chanceOfJump /= totalChance;
                    chanceOfWarning /= totalChance;
                }
                float rand = Random.Range(0f, 1f);
                if (rand < chanceOfEgg)
                {
                    _isLayingEgg = true;
                    _hasEggBeenLayed = false;
                    decalChickenAss.SetActive(true);
                }
                else if (rand < chanceOfEgg + chanceOfJump)
                {
                    _isJumping = true;
                    decalChickenAss.SetActive(true);
                }else
                {
                    _isWarning = true;
                }
            }
        }
        public void ThrowEgg()
        {
            _animator.SetBool(BOOL_EGG_NAME, true);
        }
        public void CheckIfLayingEggEnded()
        {
            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (_isLayingEgg && stateInfo.IsName(EGG_ANIMATION_NAME))
            {
                if (stateInfo.normalizedTime >= ANIMATION_TIME_UNTIL_LAYING_EGG && !_hasEggBeenLayed)
                {
                    _hasEggBeenLayed = true;
                    int randomIndex = Random.Range(1, MAX_SPAWNING_EGGS_AT_ONCE);
                    if (randomIndex >= eggSpawnPoints.Length)
                    {
                        randomIndex = eggSpawnPoints.Length;
                    }
                    for (int i = 0; i < randomIndex; i++)
                    {
                        GameObject egg = ObjectPoolManager.Instance.GivePooledObject(pooltypeMegaChickenEgg, eggSpawnPoints[i].transform.position);
                        egg.transform.rotation = Quaternion.Euler(0, 0, 0);
                    }
                }
                if (stateInfo.normalizedTime >= ANIMATION_TIME_UNTIL_CHANGE_TO_IDLE)
                {
                    _isLayingEgg = false;
                    _isIdle = true;
                    _animator.SetBool(BOOL_EGG_NAME, false);
                    decalChickenAss.SetActive(false);
                }
            }
        }
        public void Jump()
        {
            _animator.SetBool(BOOL_JUMPING_NAME, true);
            particleSystem.SetActive(true);
        }
        public void CheckIfJumpEnded()
        {
            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (_isJumping && stateInfo.IsName(JUMP_ANIMATION_NAME))
            {
                if (stateInfo.normalizedTime >= ANIMATION_TIME_UNTIL_CHANGE_TO_IDLE)
                {
                    _isJumping = false;
                    _isIdle = true;
                    _animator.SetBool(BOOL_JUMPING_NAME, false);
                    particleSystem.SetActive(false);
                    decalChickenAss.SetActive(false);
                }
            }
        }
        public void WarnPlayers()
        {
            _animator.SetBool(BOOL_WARNING_NAME, true);
            //reproduce a sound of warning
        }
        public void RotateWhileWarning()
        {
            if (_randomRotation == 0f)
            {
                SelectRandomRotationToRun();  
            }
            Quaternion targetRotation = Quaternion.Euler(0, _randomRotation, 0);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                ROTATION_SPEED * Time.deltaTime);
            if (Quaternion.Angle(transform.rotation, targetRotation) <= ROTATION_COMPLETION_ANGLE)
            {
                transform.rotation = targetRotation;
                decalChickenRun.SetActive(true);
            }
            _currentWarningTime += Time.deltaTime;
            if (_currentWarningTime >= WarningTime)
            {
                _isWarning = false;
                _isRunning = true;
                _animator.SetBool(BOOL_WARNING_NAME, false);
                _currentWarningTime = 0f;
                _randomRotation = 0f;
                decalChickenRun.SetActive(false);
            } 
        }
        private void SelectRandomRotationToRun()
        {
            _randomRotation = Random.Range(0f, 360f);
        }
        public void RunToSelectedPoint()
        {
            if (_isFlying)
            {
                return;
            }

            if (!_hasStartedRunning)
            {
                _runDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
                _hasStartedRunning = true;
            }
            _animator.SetBool(BOOL_RUNNING_NAME, true);
        }
        private void RunningMovement()
        {
            float fixedDeltaTime = Time.fixedDeltaTime;
                Vector3 nextPosition = _rigidbody.position + _runDirection * RunningSpeed * fixedDeltaTime;
                Vector3 groundSamplePosition = new Vector3(nextPosition.x, _lastGroundHeight, nextPosition.z);

                NavMeshHit groundHit;
                if (NavMesh.SamplePosition(groundSamplePosition, out groundHit, GROUND_SAMPLE_DISTANCE, NavMesh.AllAreas)
                    && (new Vector2(groundHit.position.x - nextPosition.x, groundHit.position.z - nextPosition.z).sqrMagnitude
                        <= GROUND_HORIZONTAL_TOLERANCE * GROUND_HORIZONTAL_TOLERANCE))
                {
                    nextPosition.y = groundHit.position.y + _groundHeightOffset;
                    _lastGroundHeight = groundHit.position.y;
                    _verticalVelocity = 0f;
                    _fallingTime = 0f;
                }
                else
                {
                    _verticalVelocity += Physics.gravity.y * FALL_GRAVITY_MULTIPLIER * fixedDeltaTime;
                    nextPosition.y += _verticalVelocity * fixedDeltaTime;
                    _fallingTime += fixedDeltaTime;
                    if (_fallingTime >= FALLING_TIME_UNTIL_FLYING)
                    {
                        _isFlying = true;
                        _isRunning = false;
                        _hasStartedRunning = false;
                        _animator.SetBool(BOOL_RUNNING_NAME, false);
                        nextPosition.x = _rigidbody.position.x;
                        nextPosition.z = _rigidbody.position.z;
                    }
                }

                _rigidbody.MovePosition(nextPosition);
        }
        public void FlyToStartingPoint()
        {
            if (!_isFlying)
            {
                return;
            }

            if (_flightPhase == FlightPhase.None)
            {
                Vector3 directionToStart = _originalPosition - _rigidbody.position;
                directionToStart.y = 0f;
                if (directionToStart.sqrMagnitude > 0.0001f)
                {
                    _rigidbody.rotation = Quaternion.LookRotation(directionToStart, Vector3.up);
                }

                _flightTargetHeight = Mathf.Max(_rigidbody.position.y, _originalPosition.y) + FLIGHT_HEIGHT;
                _flightPhase = FlightPhase.Ascending;
            }

            if (!_animator.GetBool(BOOL_FLYING_NAME))
            {
                _animator.SetBool(BOOL_FLYING_NAME, true);
            }
        }
        private void UpdateFlight()
        {
            float fixedDeltaTime = Time.fixedDeltaTime;
            float movementStep = FlyingSpeed * fixedDeltaTime;
            Vector3 nextPosition = _rigidbody.position;

            switch (_flightPhase)
            {
                case FlightPhase.Ascending:
                    nextPosition.y = Mathf.MoveTowards(nextPosition.y, _flightTargetHeight, movementStep);
                    if (Mathf.Approximately(nextPosition.y, _flightTargetHeight))
                    {
                        _flightPhase = FlightPhase.Horizontal;
                    }
                    break;

                case FlightPhase.Horizontal:
                    Vector3 horizontalTarget = new Vector3(_originalPosition.x, _flightTargetHeight, _originalPosition.z);
                    nextPosition = Vector3.MoveTowards(nextPosition, horizontalTarget, movementStep);
                    if ((horizontalTarget - nextPosition).sqrMagnitude <= 0.0001f)
                    {
                        nextPosition = horizontalTarget;
                        _flightPhase = FlightPhase.RotatingToOriginal;
                    }
                    break;

                case FlightPhase.RotatingToOriginal:
                    Quaternion nextRotation = Quaternion.RotateTowards(
                        _rigidbody.rotation,
                        _originalRotation,
                        FLYING_ROTATION_SPEED * fixedDeltaTime);
                    _rigidbody.MoveRotation(nextRotation);
                    if (Quaternion.Angle(nextRotation, _originalRotation) <= 0.1f)
                    {
                        _rigidbody.MoveRotation(_originalRotation);
                        _flightPhase = FlightPhase.Descending;
                    }
                    return;

                case FlightPhase.Descending:
                    nextPosition.y = Mathf.MoveTowards(nextPosition.y, _originalPosition.y, movementStep);
                    if (Mathf.Approximately(nextPosition.y, _originalPosition.y))
                    {
                        FinishFlight();
                        return;
                    }
                    break;
            }

            _rigidbody.MovePosition(nextPosition);
        }

        private void FinishFlight()
        {
            _rigidbody.position = _originalPosition;
            _rigidbody.rotation = _originalRotation;
            _isFlying = false;
            _isRunning = false;
            _isWarning = false;
            _isJumping = false;
            _isLayingEgg = false;
            _isIdle = true;
            _hasStartedRunning = false;
            _flightPhase = FlightPhase.None;
            _fallingTime = 0f;
            _verticalVelocity = 0f;
            _currentIdleTime = 0f;

            _animator.SetBool(BOOL_RUNNING_NAME, false);
            _animator.SetBool(BOOL_FLYING_NAME, false);
            _animator.SetBool(BOOL_WARNING_NAME, false);
            _animator.SetBool(BOOL_JUMPING_NAME, false);
            _animator.SetBool(BOOL_EGG_NAME, false);
        }
        public void OnPause()
        {
            _isPaused = true;
            _animator.speed = 0;
        }

        public void OnResume()
        {
            _isPaused = false;
            _animator.speed = 1;
        }
    }
}