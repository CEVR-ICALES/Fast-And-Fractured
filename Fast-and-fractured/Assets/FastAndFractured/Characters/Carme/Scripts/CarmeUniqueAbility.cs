using Enums;
using UnityEngine;
using Utilities;

namespace FastAndFractured
{
    public class CarmeUniqueAbility : BaseUniqueAbility
    {
        public GameObject chickenPrefab;
        public Transform uniqueAbilityShootPoint;
        [SerializeField]
        private PhysicsBehaviour physicsBehaviour;

        [Header("Land Point")]
        [SerializeField] private float rayCastDistance;
        [SerializeField] private LayerMask obstacleLayerMask;
        [SerializeField] private LayerMask groundLayerMask;
        [SerializeField] private float groundCheckDistance;
        [SerializeField] private float landPointYOffset;
        public bool drawDebugLines = true;


        private Vector3 _aimDirection;
        private Vector3 _userSpeedVector;
        private Ray _primaryRay;
        private Ray _groundRay;
        private RaycastHit _primaryHit;
        private RaycastHit _groundHit;
        private ITimer _durationTimer;

        [SerializeField] private ShootingHandle shootingHandle;

        private void Start()
        {
            StartCooldown();
        }

        public override bool ActivateAbility() //may be necessary to increase the range of the initial raycast considering teh car speed
        {
            if (base.ActivateAbility())
            {
                Vector3 shootingDirectionWithoutYComponent = new Vector3(shootingHandle.CurrentShootDirection.x,0,shootingHandle.CurrentShootDirection.z);
                _userSpeedVector = new Vector3(physicsBehaviour.Rb.linearVelocity.x,0,physicsBehaviour.Rb.linearVelocity.z);
                _aimDirection = shootingDirectionWithoutYComponent;
                // remove vertical component while maintaining direction relative to car
                _aimDirection = Vector3.ProjectOnPlane(_aimDirection, Vector3.up).normalized;
                CalculateLandingPoint();
                return true;
            }

            return false;
        }

        private void InitializeAbility(Vector3 landPoint)
        {
            EndAbilityEffects();
            landPoint.y = landPoint.y + landPointYOffset;
            GameObject uniqueAbility = Instantiate(chickenPrefab, uniqueAbilityShootPoint.position, Quaternion.LookRotation(_aimDirection));

            McChicken uniqueAbilityBehaviour = uniqueAbility.GetComponent<McChicken>();
            uniqueAbilityBehaviour.InitializeChicken(landPoint, _aimDirection);
            uniqueAbilityBehaviour.Creator = physicsBehaviour.gameObject;
            _durationTimer = TimerSystem.Instance.CreateTimer(abilityData.Duration, TimerDirection.INCREASE, () =>
            {
                DestroyUniqueAbility(uniqueAbilityBehaviour);
            });

        }

        private void OnAbilityCantBeInitialized()
        {
            EndAbilityEffects();
            StopCooldown();
        }

        private void DestroyUniqueAbility(McChicken uniqueAbilityBehaviour)
        {
            StopCooldown(); 
            uniqueAbilityBehaviour.KillMcChicken();
        }

        #region Calculate Landing Ppint
        private void CalculateLandingPoint()
        {
            _primaryRay.origin = uniqueAbilityShootPoint.position;
            _primaryRay.direction = _aimDirection;

            bool hitObstacle = Physics.Raycast(_primaryRay, out _primaryHit, rayCastDistance + _userSpeedVector.magnitude, obstacleLayerMask);

            Vector3 checkPoint = hitObstacle ? _primaryHit.point : _primaryRay.GetPoint(rayCastDistance);

            if (drawDebugLines)
            {
                Debug.DrawLine(uniqueAbilityShootPoint.position, checkPoint, Color.green, 8f);
            }

            CheckDownwardRaycast(checkPoint);

        }

        private void CheckDownwardRaycast(Vector3 origin)
        {
            _groundRay.origin = origin;
            _groundRay.direction = Vector3.down;

            bool hitPoint = Physics.Raycast(_groundRay, out _groundHit, groundCheckDistance, groundLayerMask);

            if (drawDebugLines)
            {
                Debug.DrawLine(origin, _groundHit.point , Color.blue, 8f);
            }

            if (hitPoint)
            {
                InitializeAbility(_groundHit.point);
            } else
            {
                OnAbilityCantBeInitialized();
            }
        }

        #endregion

    }
}

