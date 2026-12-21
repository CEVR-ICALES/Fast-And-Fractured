using System;
using System.Collections.Generic;
using Enums;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Utilities;
using Utilities.Managers.PauseSystem;

namespace FastAndFractured
{
    public class StatsController : MonoBehaviour, IPausable
    {

        [SerializeField]
        private CharacterData charDataSO;
        [SerializeField]
        private VehicleVfxController vehicleVfxController;

        [Header("CURRENT STATS")]

        [Header("Health")]

        #region CharStats
        [SerializeField] private float currentEndurance;
        public float Endurance { get => currentEndurance; }
        public float MaxEndurance { get => charDataSO.MaxEndurance; }
        public bool IsInvulnerable { get => charDataSO.Invulnerable;  private set => charDataSO.Invulnerable = value; }

        [Header("Movement")]
        [SerializeField] private float currentMaxSpeed;
        [SerializeField] private float currentMaxSpeedDashing;
        [SerializeField] private float currentMaxSpeedAscend;
        [SerializeField] private float currentMaxSpeedDescend;
        [SerializeField] private float currentAcceleration;
        private float _currentMaxSpeedMultiplier;

        public CharacterData CharacterData { get => charDataSO; set => charDataSO = value; }   
        public float MaxSpeed { get => currentMaxSpeed; }
        public float MaxSpeedDashing { get => currentMaxSpeedDashing; }
        public float MaxSpeedAscend { get => currentMaxSpeedAscend; }
        public float MaxSpeedDescend { get => currentMaxSpeedDescend; }
        public float MaxSpeedMultiplier { get => MaxSpeedMultiplier; }
        public float MinSpeed { get => charDataSO.MinSpeed; }

        public float AirRotationForce { get => charDataSO.AerialRotationSpeed; }
        public float Acceleration { get => currentAcceleration; }
        public float BrakeTorque { get => charDataSO.BrakeTorque; }
        public float Handling { get => charDataSO.Handling; }
        public float HandlingSmothnees { get => charDataSO.HandlingSmoothnes; }
        public float DashTime { get => charDataSO.DashTime; }
        public float DriftThreshold { get => charDataSO.DriftThreshold; }
        public float DriftingFactorToSpeed { get => charDataSO.DriftingFactorToSpeed; }
        public float DriftingSmoothFactor { get => charDataSO.DriftingSmoothFactor; }
        public float DriftForce { get => charDataSO.DriftForce; }

        //Wheels
        public float FrontWheelsStrenghtFactor { get => charDataSO.FrontWheelsStrenghtFactor; }
        public float RearWheelsStrenghtFactor { get => charDataSO.RearWheelsStrenghtFactor; }

        //Roll Prevention
        public float BaseDownwardForce { get => charDataSO.BaseDownwardForce; }
        public float TurningForceMultiplier { get => charDataSO.TurningForceMultiplier; }
        public float SpeedForceMultiplier { get => charDataSO.SpeedForceMultiplier; }

        [Header("Damage")]

        [SerializeField] private float currentNormalShootDMG;
        [SerializeField] private float currentPushShootForce;
        public float NormalShootDamage { get => currentNormalShootDMG; }
        public float NormalShootAngle { get => charDataSO.NormalShootAngle; }
        public float CurrentPushShootForce { get => currentPushShootForce; }
        public float PushShootForce { get => charDataSO.PushShootFORCE; }
        public float ExplosionRadius { get => charDataSO.ExplosionRadius; }
        public Vector3 ExplosionCenterOffset { get => charDataSO.ExplosionCenterOffset; }

        //Shoot Movement
        public float NormalShootSpeed { get => charDataSO.NormalShootSpeed; }
        public float NormalShootCadenceTime { get => charDataSO.NormalShootCadenceTime; }
        public float NormalShootMaxRange { get => charDataSO.NormalShootMaxRange; }
        public float PushShootRange { get => charDataSO.PushShootRange; }
        public float PushShootAngle { get => charDataSO.PushShootAngle; }
        public float PushShootGravityMultiplier { get => charDataSO.PushShootGravityMultiplier; }
        public int PushShootBounceNum { get => charDataSO.PushShootBounceNum; }
        public float PushShootBounceForce { get => charDataSO.PushShootBounceForce; }
        public float MineShootAngle { get => charDataSO.MineShootAngle; }
        public float MineShootRange { get => charDataSO.MineShootRange; }

        [Header("Physics")]
        [SerializeField]
        private float currentWeight;
        public float Weight { get => charDataSO.Weight; }
        [SerializeField]
        public float currentBaseForce;
        public float BaseForce { get => charDataSO.BaseForce; }
        public float FrontalHitAnlgeThreshold { get => charDataSO.FrontalHitAnlgeThreshold; }
        public float EnduranceImportanceWhenColliding { get => charDataSO.EnduranceImportanceWhenColliding; }

        [Header("COOLDOWNS")]

        [SerializeField] private float currentCooldownSpeed;

        public float CooldownSpeed { get => currentCooldownSpeed; }
        public float DashCooldown { get => charDataSO.DashCooldown; }
        public float PushCooldown { get => charDataSO.PushShootCooldown; }
        public float MineExplosionTime { get=>  charDataSO.MineExplosionTime; }
        public float UniqueCooldown { get => charDataSO.UniqueAbilityCooldown; }
        public float NormalOverHeat { get => charDataSO.NormalShootOverHeat; }

        //SKINS
        public int SkinCount { get => _skinCount; }
        private int _skinCount = 0;
        #endregion
        public bool IsPlayer => _isPlayer;
        private bool _isPlayer = false;
        private const float ERROR_GET_STAT_FLOAT = -1;
        public UnityEvent<float,GameObject> onEnduranceDamageTaken;
        public UnityEvent<float> onEnduranceDamageHealed;
        public UnityEvent<float,GameObject,bool> onDead;
        public UnityEvent onInvulnerabilityAdded;
        public UnityEvent onInvulnerabilityLost;
        private ITimer _deadTimer;
        public IKillCharacters CurrentKiller { get => _currentKiller; }
        private IKillCharacters _currentKiller;

        [Header("GAME STATS")]

        public float totalDamageTaken = 0f;
        public float totalDamageDealt = 0f;
        public float totalDistanceDriven = 0f;
        public int totalKills = 0;
        public GameObject lastEnemyThatPushedMe;
        private Vector3 _lastPosition;

        const string BULLET_EFFECT_NAME = "Bullet_Effect";
        const float TIME_IN_SCREEN = 0.2f;

        #region START EVENTS
        public void CustomStart()
        {
            //just for try propouses
            charDataSO.Invulnerable = false;
            if (transform.parent) { 
            _isPlayer = !transform.parent.TryGetComponent<EnemyAIBrain>(out var enemyAIBrain);
            }
            //For Try Propouses. Delete when game manager call the function SetCharacter()
            InitCurrentStats();
            _lastPosition = transform.position;
            ListOfCharactersSkins listOfCharactersSkins = Resources.Load<ListOfCharactersSkins>(LevelConstants.LIST_OF_CHARACTERS_SKINS_PATH);
            int skinIndex = listOfCharactersSkins.listOfCharacters.IndexOf(charDataSO.CharacterName);
            _skinCount = listOfCharactersSkins.listOfCharactersSkinCount[skinIndex];
        }
        private void OnEnable()
        {
            PauseManager.TryRegisterPausable(this);
        }

        private void OnDisable()
        {
            if (PauseManager.HasInstance)
            {
                PauseManager.TryUnregisterPausable(this);
            }
        }

        #endregion
        void Update()
        {
            totalDistanceDriven += Vector3.Distance(transform.position, _lastPosition);
            _lastPosition = transform.position;
        }
        public void SetCharacter(CharacterData charData)
        {
            var copyOfCharData = Instantiate(charData);
            if (copyOfCharData != null)
            {
                charDataSO = copyOfCharData;
                InitCurrentStats();
            }
        }
        private void InitCurrentStats()
        {
            //Health
            currentEndurance = charDataSO.MaxEndurance;
            _overflowDamage = 0f;
            //Movement
            currentMaxSpeed = charDataSO.MaxSpeed;
            currentMaxSpeedDashing = charDataSO.MaxSpeedDashing;
            currentAcceleration = charDataSO.Acceleration;
            currentMaxSpeedAscend = charDataSO.MaxSpeedAscend;
            currentMaxSpeedDescend = charDataSO.MaxSpeedDescend;
            //Damage
            currentNormalShootDMG = charDataSO.NormalShootDMG;
            currentPushShootForce = charDataSO.PushShootFORCE;
            //Physics
            currentWeight = charDataSO.Weight;
            currentBaseForce = charDataSO.BaseForce;
            //Cooldowns
            currentCooldownSpeed = charDataSO.CooldownSpeed;
        }
        [ContextMenu(nameof(DebugTake100Endurance))]
        public void DebugTake100Endurance()
        {
            TakeEndurance(100, false,gameObject);
        }
        [ContextMenu(nameof(DebugRecover100Endurance))]
        public void DebugRecover100Endurance()
        {
            RecoverEndurance(100, false);
        }
        [ContextMenu(nameof(DebugDie))]
        public void DebugDie()
        {
            Dead();
        }
        public bool DebugGodMode { get; set; }


        #region Health
        private const float PERCENT = 100f;
        private float _overflowDamage;
        public float OverflowDamage { get => _overflowDamage; set => _overflowDamage = Mathf.Max(0f, value); }
        public float DamagePercent => MaxEndurance > 0f ? (MaxEndurance - currentEndurance + _overflowDamage) / MaxEndurance * 100f : 0f;

        public void TakeEndurance(float substract, bool isProduct,GameObject whoMadeTheDamage)
        {
            if (DebugGodMode) return;
            if (substract > 0)
            {
                if (!IsInvulnerable)
                {
                    totalDamageTaken += substract;
                    float enduranceBefore = currentEndurance;
                    if (ChoseCharToMod(Stats.ENDURANCE, -substract, isProduct))
                    {
                        if (!isProduct) _overflowDamage += Mathf.Max(0f, substract - (enduranceBefore - currentEndurance));
                        onEnduranceDamageTaken?.Invoke(substract,whoMadeTheDamage);
                        vehicleVfxController.HandleOnEnduranceChanged(currentEndurance / MaxEndurance);
                        if (_isPlayer)
                        {
                            HUDManager.Instance.UpdateHealthBar(currentEndurance, charDataSO.MaxEndurance, _overflowDamage);
                            if (whoMadeTheDamage.GetComponent<CarMovementController>()!= null)
                            {
                                HUDManager.Instance.UpdateUIEffect(UIDynamicElementType.BULLET_EFFECT, ResourcesManager.Instance.GetResourcesSprite(BULLET_EFFECT_NAME), TIME_IN_SCREEN);
                            }
                        }
                    }
                    else
                        Debug.LogWarning("Stat selected doesn't exist or can't be modified. " +
                            "Comprove if ChooseCharToMod method of class Stats Controller contains this states");
                }
                else
                {
                    LoseInvulnerability();
                }
            }
            else Debug.LogWarning("Value can't be negative or 0.");
        }
        public void ActivateInvulnerability()
        {
            IsInvulnerable = true;
            onInvulnerabilityAdded?.Invoke();
        }
        public void LoseInvulnerability()
        {
            IsInvulnerable = false;
            onInvulnerabilityLost?.Invoke();
        }

        public void RecoverEndurance(float sum, bool isProduct)
        {
            if (sum > 0)
            {
                float healedOverflow = isProduct ? 0f : Mathf.Min(sum, _overflowDamage);
                _overflowDamage -= healedOverflow;
                float toEndurance = sum - healedOverflow;
                if (toEndurance <= 0f || ChoseCharToMod(Stats.ENDURANCE, toEndurance, isProduct))
                {
                    onEnduranceDamageHealed?.Invoke(sum);
                    vehicleVfxController.HandleOnEnduranceChanged(currentEndurance / MaxEndurance);
                    if(_isPlayer)
                    {
                        HUDManager.Instance.UpdateHealthBar(currentEndurance, charDataSO.MaxEndurance, _overflowDamage);
                    }
                } else
                {
                    Debug.LogWarning("Stat selected doesn't exist or can't be modified. " +
                                            "Comprove if ChooseCharToMod method of class Stats Controller contains this states");
                }
            }
        }
        public GameObject GetFinalAnimation(string characterCode, bool isWin)
        {
            return charDataSO.GetFinalAnimation(characterCode, isWin);
        }

        public void GetKilledNotify(IKillCharacters killer, bool escapedDead,float damageXSecond)
        {
            if (killer == _currentKiller)
            {
                if (escapedDead)
                {
                    _deadTimer?.StopTimer();
                    _deadTimer = null;
                    _currentKiller = null;
                }
            }
            else
            {
                if (_currentKiller != null)
                {
                    if (killer.KillPriority > _currentKiller.KillPriority)
                    {
                        if (_deadTimer != null)
                        {
                            _currentKiller = killer;
                            float newTime = _deadTimer.GetData().CurrentTime >= killer.KillTime ? killer.KillTime : _deadTimer.GetData().CurrentTime;
                            _deadTimer.StopTimer();
                            SetDeadTimer(killer, newTime,damageXSecond);
                        }
                    }
                }
                else
                {
                    _currentKiller = killer;
                    SetDeadTimer(killer, killer.KillTime,damageXSecond);
                }
            }
        }

        private void SetDeadTimer(IKillCharacters killer,float time,float damageXSecond)
        {
            _deadTimer = TimerSystem.Instance.CreateTimer(time, onTimerDecreaseComplete: () =>
            {
                _deadTimer = null;
                if (killer.OverflowsBeforeKilling) SetOverflowTimer(killer);
                else Dead();
            }, onTimerDecreaseUpdate : (float time) =>
            {
                if (damageXSecond > 0)
                {
                    TakeEndurance(damageXSecond * Time.deltaTime,false,killer.GetKillerGameObject());
                }
            });
        }

        private void SetOverflowTimer(IKillCharacters killer)
        {
            _deadTimer = TimerSystem.Instance.CreateTimer(StormOverflow.SecondsToExplode(DamagePercent / PERCENT), onTimerDecreaseComplete: () =>
            {
                _deadTimer = null;
                Dead();
            }, onTimerDecreaseUpdate: (float timeLeft) =>
            {
                float damage = DamagePercent / PERCENT;
                float grown = StormOverflow.Grow(damage, Time.deltaTime);
                if (grown > damage) TakeEndurance((grown - damage) * MaxEndurance, false, killer.GetKillerGameObject());
            });
        }

        public void OnPause()
        {
            if(_deadTimer != null)
            {
                _deadTimer.PauseTimer();
            }
        }

        public void OnResume()
        {
            if (_deadTimer != null)
            {
                _deadTimer.ResumeTimer();
            }
        }

        public void Dead()
        {
            if (DebugGodMode) return;
            charDataSO.Invulnerable = true;
            vehicleVfxController.OnDead(); // charDataSO.DelayTime has to match the die suckingVfx timer more or less so that it can be fully seen
            onDead?.Invoke(charDataSO.DeadDelay,transform.gameObject,_isPlayer);
            if (lastEnemyThatPushedMe != null)
            {
                lastEnemyThatPushedMe.GetComponent<StatsController>().totalKills += 1;
                lastEnemyThatPushedMe.GetComponent<StatsController>().CelebrateKill();
            }
        }
        public void CelebrateKill()
        {
            GameplayAudio.PlayPersonal(GameAudioCues.CommonKill, this);
        }

        public float GetEndurancePercentage()
        {
            return Endurance / MaxEndurance * 100;
        }
        #endregion

        #region OtherStats
        #region StatsModificators
        public void UpgradeCharStat(Stats type, float sum)
        {
            if (IsStatAndModificatorCorrect(type, sum))
            {
                if (!ChoseCharToMod(type, sum, false))
                {
                    Debug.LogWarning("Stat of "+type+" selected doesn't exist or can't be modified. " +
                     "Comprove if ChooseCharToMod method of class Stats Controller contains this states");
                }
            }
            else
                Debug.LogWarning("Value can't be positive or you are trying to change the endurance." +
                    " If that's the case, use the TakeEndurance or RecoverEndurance methods.");

        }

        public void ReduceCharStat(Stats type, float subtrahend)
        {
            if (IsStatAndModificatorCorrect(type, subtrahend))
            {
                if (!ChoseCharToMod(type, -subtrahend, false))
                {
                    Debug.LogWarning("Stat of " + type +" selected doesn't exist or can't be modified. " +
                    "Comprove if ChooseCharToMod method of class Stats Controller contains this states");
                }
            }
            else
                Debug.LogWarning("Value can't be positive or you are trying to change the endurance." +
                  " If that's the case, use the TakeEndurance or RecoverEndurance methods.");
        }

        public void ProductCharStats(Stats type, float multiplier)
        {
            if (IsStatAndModificatorCorrect(type, multiplier))
            {
                if (!ChoseCharToMod(type, multiplier, true))
                {
                    Debug.LogWarning("Stat selected doesn't exist or can't be modified. " +
                    "Comprove if ChooseCharToMod method of class Stats Controller contains this states");
                }
            }
            else
                Debug.LogWarning("Value can't be positive or you are trying to change the endurance." +
                 " If that's the case, use the TakeEndurance or RecoverEndurance methods.");
        }

        private bool ChoseCharToMod(Stats stat, float mod, bool isProduct)
        {
            switch (stat)
            {
                case Stats.MAX_SPEED:
                    currentMaxSpeed = ModCharStat(currentMaxSpeed, mod, charDataSO.MinSpeed, charDataSO.MaxSpeed * charDataSO.MaxSpeedMultiplier, isProduct, false);
                    currentMaxSpeedDashing = ModCharStat(currentMaxSpeedDashing, mod, charDataSO.MinSpeed, charDataSO.MaxSpeedDashing * charDataSO.MaxSpeedMultiplier, isProduct, false);
                    currentMaxSpeedAscend = ModCharStat(currentMaxSpeedAscend, mod, charDataSO.MinSpeed, charDataSO.MaxSpeedAscend * charDataSO.MaxSpeedMultiplier, isProduct, false);
                    currentMaxSpeedDescend = ModCharStat(currentMaxSpeedDescend, mod, charDataSO.MinSpeed, charDataSO.MaxSpeedDescend * charDataSO.MaxSpeedMultiplier, isProduct, false);
                    return true;
                case Stats.MAX_SPEED_MULTIPLIER:
                    _currentMaxSpeedMultiplier = ModCharStat(_currentMaxSpeedMultiplier, mod, 1, float.MaxValue, isProduct, false);
                    return true;
                //case Stats.MAX_SPEED_MULTIPLIER:
                //    _currentMaxSpeedMultiplier = ModCharStat(_currentMaxSpeedMultiplier, mod, 1, float.MaxValue, isProduct);
                //    return true;
                case Stats.ACCELERATION:
                    currentAcceleration = ModCharStat(currentAcceleration, mod, charDataSO.MinAcceleration, charDataSO.MaxAcceleration, isProduct, false);
                    return true;
                case Stats.ENDURANCE:
                    currentEndurance = ModCharStat(currentEndurance, mod, charDataSO.MinEndurance, charDataSO.MaxEndurance, isProduct, true);
                    return true;
                case Stats.NORMAL_DAMAGE:
                    currentNormalShootDMG = ModCharStat(currentNormalShootDMG, mod, charDataSO.MinNormalShootDMG, charDataSO.MaxNormalShootDMG, isProduct, true);
                    return true;
                case Stats.PUSH_FORCE:
                    //Needs implementation
                    currentPushShootForce = ModCharStat(currentPushShootForce, mod, 0, float.MaxValue, isProduct, false);
                    return true;
                case Stats.WEIGHT:
                    currentWeight = ModCharStat(currentWeight, mod, 0, float.MaxValue, isProduct, false);
                    return true;
                case Stats.BASE_FORCE:
                    currentBaseForce = ModCharStat(currentBaseForce, mod, 0, float.MaxValue,isProduct,false);
                    return true;
                case Stats.COOLDOWN_SPEED:
                    currentCooldownSpeed = ModCharStat(currentCooldownSpeed, mod, 0, 10, isProduct, true);
                    return true;
            }
            return false;
        }

        private float ModCharStat(float charStat, float mod, float minVal, float maxVal, bool isProduct, bool applyClamp)
        {
            charStat = isProduct ? charStat * mod : charStat + mod;

            if (applyClamp)
            {
                charStat = Mathf.Clamp(charStat, minVal, maxVal);

            }
            return charStat;
        }
        public void AddDealtDamage(float damage)
        {
            totalDamageDealt += damage;
        }
        #endregion
        #region TemporalModificators
        public void TemporalStatUp(Stats type, float sum, float time)
        {
            TemporalStatMod(type, sum, time, false);
        }
        public void TemporalStatDown(Stats type, float subtrahend, float time)
        {
            TemporalStatMod(type, -subtrahend, time, false);
        }

        public void TemporalProductStat(Stats type, float multiplier, float time)
        {
            TemporalStatMod(type, multiplier, time, true);
        }

        private void TemporalStatMod(Stats type, float mod, float time, bool isProduct)
        {
            float previousValue = GetCurrentStat(type);
            ChoseCharToMod(type, mod, isProduct);
            float currentValue = GetCurrentStat(type);
            if (previousValue == ERROR_GET_STAT_FLOAT || currentValue == ERROR_GET_STAT_FLOAT)
            {
                Debug.LogWarning("Stat selected doesn't exist or can't be modified. " +
                   "Comprove if GetCurrentStat method of class Stats Controller contains this states");
            }
            RemoveStatModificationByTimer(previousValue, currentValue, type, previousValue < currentValue, time);
        }

        private void RemoveStatModificationByTimer(float previousValue, float currentValue, Stats stat, bool iscurrentBigger, float time)
        {
            float mod = iscurrentBigger ? 1 / (currentValue / previousValue) : previousValue / currentValue;

            TimerSystem.Instance.CreateTimer(time, onTimerDecreaseComplete: () =>
            {
                ChoseCharToMod(stat, mod, true);
            });
        }
        #endregion  

        public float GetCurrentStat(Stats type)
        {
            switch (type)
            {
                case Stats.MAX_SPEED:
                    return currentMaxSpeed;
                case Stats.ACCELERATION:
                    return currentAcceleration;
                case Stats.ENDURANCE:
                    return currentEndurance;
                case Stats.NORMAL_DAMAGE:
                    return currentNormalShootDMG;
                case Stats.PUSH_FORCE:
                    return currentPushShootForce;
                case Stats.COOLDOWN_SPEED:
                    return currentCooldownSpeed;
                case Stats.MAX_SPEED_MULTIPLIER:
                    return _currentMaxSpeedMultiplier;
            }
            return ERROR_GET_STAT_FLOAT;
        }

        private bool IsStatAndModificatorCorrect(Stats type, float mod)
        {
            return mod > 0 && type != Stats.ENDURANCE;
        }
        #endregion
    }
}
