using UnityEngine;
using StateMachine;
using Utilities;
using UnityEngine.VFX;
using Utilities.Managers.PauseSystem;

namespace FastAndFractured
{
    public class JosefinoUniqueAbility : BaseUniqueAbility, IPausable
    {
        [Tooltip("Endurance amount to recover based on Josefino Max Endurance")]
        [Range(10f,100f)]
        [SerializeField] private float enduranceRecoveryAmount = 25f;
        [SerializeField] private GameObject perfumeShield;
        private VisualEffect[] _perfumeShieldVFXs;
        private ParticleSystem[] _perfumeParticleSystems;
        [SerializeField] private float endAbilityDelay = 0.4f;
        [SerializeField] private float disableShieldDelay = 1f;
        private ITimer _disableShieldDelayTimer = null;
        private ITimer _endAbilityDelayTimer = null;
        private StatsController _statsController;

        private const string ON_PLAY_VFX_EVENT = "OnPlay";
        private const string ON_STOP_VFX_EVENT = "OnStop";
        private const float PARTICLES_LIFETIME_ON_END_ABILITY = 0.2f;
        private const float PARTICLES_END_OF_ABILITY_EXTRA_SPEED = 1.2f;

        private bool _isPaused = false;

        public override bool ActivateAbility()
        {
            if (base.ActivateAbility())
            {
                AbilityEffect();
                return true;
            }
       

            return false;
        }

        private void Start()
        {
            StartCooldown();
            _statsController = GetComponent<StatsController>();
            if (perfumeShield != null)
            {
                perfumeShield.SetActive(false);
                _perfumeShieldVFXs = perfumeShield.GetComponentsInChildren<VisualEffect>();
                _perfumeParticleSystems = perfumeShield.GetComponentsInChildren<ParticleSystem>();
            }
            PauseManager.Instance.RegisterPausable(this);
        }

        protected override void StartAbilityEffects()
        {
            base.StartAbilityEffects();
            if (_disableShieldDelayTimer != null)
            {
                _disableShieldDelayTimer.StopTimer();
                _disableShieldDelayTimer = null;
            }
            if(_endAbilityDelayTimer != null)
            {
                _endAbilityDelayTimer.StopTimer();
                _endAbilityDelayTimer = null;
            }
            perfumeShield.SetActive(true);
            foreach (VisualEffect visualEffect in _perfumeShieldVFXs)
           {
             visualEffect.SendEvent(ON_PLAY_VFX_EVENT);
           }
            foreach (ParticleSystem particleSystem in _perfumeParticleSystems)
            {
                ParticleSystem.MainModule mainModule = particleSystem.main;
                mainModule.loop = true;
            }
        }

        private void AbilityEffect()
        {
            float enduranceToRecover = _statsController.MaxEndurance * (enduranceRecoveryAmount / 100);
           _statsController.RecoverEndurance(enduranceToRecover, false);
        }

        protected override void EndAbilityEffects()
        {            
            //This delay is added because some explosion might destroy the shield and affect josefino after it
            _endAbilityDelayTimer = TimerSystem.Instance.CreateTimer(endAbilityDelay, onTimerDecreaseComplete: () =>
            {
                base.EndAbilityEffects();

            });
            foreach (VisualEffect visualEffect in _perfumeShieldVFXs)
            {
                visualEffect.Reinit();
                visualEffect.SendEvent(ON_STOP_VFX_EVENT);
            }

            foreach (ParticleSystem particleSystem in _perfumeParticleSystems)
            {
                ParticleSystem.MainModule mainModule = particleSystem.main;
                mainModule.loop = false;
                
                ParticleSystem.Particle[] particles = new ParticleSystem.Particle[mainModule.maxParticles];
                int aliveParticles = particleSystem.GetParticles(particles);
                for(int i= 0; i< aliveParticles; i++)
                {
                    particles[i].remainingLifetime = PARTICLES_LIFETIME_ON_END_ABILITY;
                }
               particleSystem.SetParticles(particles,aliveParticles);
            }
            _disableShieldDelayTimer = TimerSystem.Instance.CreateTimer(disableShieldDelay, onTimerDecreaseUpdate:(float time)=> {
                foreach (ParticleSystem particleSystem in _perfumeParticleSystems)
                {
                    ParticleSystem.MainModule mainModule = particleSystem.main;

                    ParticleSystem.Particle[] particles = new ParticleSystem.Particle[mainModule.maxParticles];
                    int aliveParticles = particleSystem.GetParticles(particles);
                    for (int i = 0; i < aliveParticles; i++)
                    {
                        particles[i].velocity = particles[i].velocity.normalized * (particles[i].velocity.magnitude + PARTICLES_END_OF_ABILITY_EXTRA_SPEED);
                    }
                    particleSystem.SetParticles(particles, aliveParticles);
                }
            }, onTimerDecreaseComplete:()=>
            {
              perfumeShield.SetActive(false);
            });
        }
        public void OnInvulnerabilityLost()
        {
            EndAbilityEffects();
        }

        public void OnPause()
        {
            if (isAbilityActive&&!_isPaused)
            {
                foreach (VisualEffect visualEffect in _perfumeShieldVFXs)
                {
                    visualEffect.pause = true;
                }
                foreach(ParticleSystem particleSystem in _perfumeParticleSystems)
                {
                    particleSystem.Pause();
                }
                _isPaused = true;
            }
        }

        public void OnResume()
        {
            if (_isPaused)
            {
                foreach (VisualEffect visualEffect in _perfumeShieldVFXs)
                {
                    visualEffect.pause = false;
                }
                foreach (ParticleSystem particleSystem in _perfumeParticleSystems)
                {
                    particleSystem.Play();
                }
                _isPaused = false;
            }
        }

        private void OnDisable()
        {
            foreach (ParticleSystem particleSystem in _perfumeParticleSystems)
            {
                ParticleSystem.MainModule mainModule = particleSystem.main;
                mainModule.loop = true;
            }
            PauseManager.Instance?.UnregisterPausable(this);
        }
    }

}
