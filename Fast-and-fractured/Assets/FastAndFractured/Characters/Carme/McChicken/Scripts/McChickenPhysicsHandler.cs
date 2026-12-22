using UnityEngine;
using Utilities;
using Enums;

namespace FastAndFractured
{
    [RequireComponent(typeof(Collider))]
    public class McChickenPhysicsHandler : MonoBehaviour
    {
        public bool IsGrounded => _isGrounded;
        public Vector3 GroundNormal => _groundNormal;

        [Header("Collision Settings")]
        [SerializeField] private LayerMask groundLayerMask;
        [SerializeField] private LayerMask wallLayerMask;
        [SerializeField] private LayerMask charLayerMask;
        [SerializeField] private float bounceForce = 8f;
        [SerializeField] private float bounceCooldown = 0.5f;
        [SerializeField] private float bounceDuration;
        [SerializeField] private float climbingDotThreshold = 0.7f;
        [SerializeField] private float chickenForce;
        [SerializeField] private float applyImpulseTime = 0.5f;
        [SerializeField] private float onCollisionspeedLimit = 600f;
        private const float GROUNDED_GRACE_TIME = 0.8f;
        private const float FORCE_Y_OFFSET = 0.25f;

        private Rigidbody _rb;
        private McChickenMovement _movementHandler;
        private McChickenVisuals _visualsHandler;
        private Vector3 _groundNormal;
        private Vector3 _wallNormal;
        private float _lastBounceTime;
        private float _lastGroundedTime;
        private bool _isGrounded;


        private ITimer _bounceTimer;
        private ITimer _charCollisionTimer;
        private const float ENDURANCE_DAMAGE_ON_COLLISION = 1f;
        public void Initialize(Rigidbody rb, McChickenMovement movement, McChickenVisuals visuals)
        {
            _rb = rb;
            _movementHandler = movement;
            _visualsHandler = visuals;
        }


        private void OnCollisionEnter(Collision collision)
        {
            if (IsInLayerMask(collision.gameObject.layer, wallLayerMask))
            {
                if(!_movementHandler.IsInCeling)
                {
                    HandleWallCollision(collision);
                } else
                {
                    _movementHandler.StopIsOnCeiling();
                    HandleWallCollision(collision);
                }
            }

            if(IsInLayerMask(collision.gameObject.layer, charLayerMask))
            {
                HandleCharCollision(collision);
            }
            CacheGroundContacts(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            CacheGroundContacts(collision);
        }

        private void HandleWallCollision(Collision collision)
        {
            if (Time.time < _lastBounceTime + bounceCooldown || Vector3.Dot(_movementHandler.MoveDirection, -collision.contacts[0].normal) < climbingDotThreshold) return;

            _lastBounceTime = Time.time;
            _wallNormal = collision.contacts[0].normal;
            Vector3 bounceDir = Vector3.Reflect(_movementHandler.MoveDirection, _wallNormal);
            ChickenClimbeable climbeable;
            _rb.AddForce(bounceDir * bounceForce, ForceMode.Impulse);

            if(collision.gameObject.TryGetComponent(out climbeable))
            {
                _bounceTimer = TimerSystem.Instance.CreateTimer(bounceDuration, TimerDirection.DECREASE, onTimerDecreaseComplete: () =>
                {
                    NotifyStartClimbing(climbeable.GetLandingPoint(transform.position));
                });
            }
        }

        private void HandleCharCollision(Collision collision)
        {
            PhysicsBehaviour physicsBehaviour;
            StatsController statsController;
            if(collision.gameObject.TryGetComponent(out physicsBehaviour))
            {
                _rb.isKinematic = true;
                _charCollisionTimer = TimerSystem.Instance.CreateTimer(bounceDuration, TimerDirection.DECREASE, onTimerDecreaseComplete: () =>
                {
                    _rb.isKinematic = false;
                });
                if (physicsBehaviour.CarImpactHandler.CheckForModifiedCarState() == ModifiedCarState.JOSEFINO_INVULNERABLE)
                {
                    physicsBehaviour.CarImpactHandler.OnHasBeenPushed(physicsBehaviour);
                    physicsBehaviour.OnCarHasBeenPushed();
                    return;
                }
                if (collision.gameObject.TryGetComponent(out statsController))
                {
                    float otherCarEnduranceFactor = statsController.Endurance / statsController.MaxEndurance; // calculate current value of the other car endurance
                    float otherCarWeight = statsController.Weight;
                    float otherCarEnduranceImportance = statsController.EnduranceImportanceWhenColliding;
                    Vector3 collisionNormal = -collision.contacts[0].normal;
                    float chickenForceWithCarFactor = physicsBehaviour.CalculateForceToApplyToOtherCar(otherCarEnduranceFactor, otherCarWeight, otherCarEnduranceImportance, chickenForce);
                    Vector3 finalForce = (collisionNormal + Vector3.up * FORCE_Y_OFFSET).normalized * chickenForceWithCarFactor;
                    if (!physicsBehaviour.HasBeenPushed)
                    {

                        physicsBehaviour.StatsController.TakeEndurance(ENDURANCE_DAMAGE_ON_COLLISION, false, gameObject);
                        physicsBehaviour.CarImpactHandler.OnHasBeenPushed(physicsBehaviour);
                        physicsBehaviour.ApplyImpulse(finalForce, ForceMode.Impulse, true, applyImpulseTime, true, onCollisionspeedLimit);
                        if (collision.gameObject == gameObject.GetComponent<McChicken>().Creator)
                        {
                            return;
                        }
                       statsController.lastEnemyThatPushedMe = gameObject.GetComponent<McChicken>().Creator;
                    }
                }
                
            }
        }

        private void NotifyStartClimbing(Vector3 climbPoint)
        {
            _movementHandler.PrepareClimbing(climbPoint);
        }

        private bool IsInLayerMask(int layer, LayerMask layerMask)
        {
            return (layerMask.value & (1 << layer)) != 0;
        }

        private void CacheGroundContacts(Collision collision)
        {
            if (_movementHandler.IsClimbing) return;

            if (!IsInLayerMask(collision.gameObject.layer, groundLayerMask)) return;

            _movementHandler.StopIsOnCeiling();
            _groundNormal = collision.contacts[0].normal;
            _isGrounded = true;
            _lastGroundedTime = Time.time;
              
        }

        public void UpdateGroundState()
        {
            _isGrounded = Time.time < _lastGroundedTime + GROUNDED_GRACE_TIME;
        }

        public void UpdateGroundStateBool(bool value)
        {
            _isGrounded = value;
        }

    }
}

