using UnityEngine;
using UnityEngine.AI;
using Utilities;
using Enums;
using Utilities.Managers.PauseSystem;
namespace FastAndFractured
{
    public class ChickenBrain : MonoBehaviour, IPausable
    {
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
        public Pooltype pooltypeMegaChickenEgg;
        public GameObject[] eggSpawnPoints;
        public GameObject particleSystem;
        public Animator Animator { get => _animator; }
        private Animator _animator;
        private bool _isPaused = false;
        private bool _hasEggBeenLayed = false;
        private Vector3 _originalPosition;
        private Quaternion _originalRotation;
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
        private const float RUNNING_SPEED = 100f;
        private const float FLYING_SPEED = 30f;
        private const float ROTATION_SPEED = 1f;
        private const float WarningTime = 5f;
        private float _currentWarningTime = 0f;
        private float randomRotation = 0f;

        void OnEnable()
        {
            PauseManager.Instance?.RegisterPausable(this);
        }
        void Start()
        {
            _animator = GetComponent<Animator>();
            _originalPosition = transform.position;
            _originalRotation = transform.rotation;
            particleSystem.SetActive(false);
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
                }
                else if (rand < chanceOfEgg + chanceOfJump)
                {
                    _isJumping = true;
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
            if (randomRotation == 0f)
            {
                SelectRandomRotationToRun();  
            }
            Quaternion targetRotation = Quaternion.Euler(0, randomRotation, 0);
            if (transform.rotation != targetRotation)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, ROTATION_SPEED * Time.deltaTime);
            }
            _currentWarningTime += Time.deltaTime;
            if (_currentWarningTime >= WarningTime)
            {
                _isWarning = false;
                _isRunning = true;
                _animator.SetBool(BOOL_WARNING_NAME, false);
                _currentWarningTime = 0f;
                randomRotation = 0f;
            } 
        }
        private void SelectRandomRotationToRun()
        {
            randomRotation = Random.Range(0f, 360f);
        }
        public void RunToSelectedPoint()
        {
            if(_animator.GetBool(BOOL_RUNNING_NAME) == false)
            {
                _animator.SetBool(BOOL_RUNNING_NAME, true);
            }
        }
        public void FlyToSelectedPoint()
        {
            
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