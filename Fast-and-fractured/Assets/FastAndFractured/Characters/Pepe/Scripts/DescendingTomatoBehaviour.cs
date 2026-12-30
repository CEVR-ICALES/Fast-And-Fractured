using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StateMachine;
using Enums;
using Utilities;
using Utilities.Managers.PauseSystem;

namespace FastAndFractured
{
    public class DescendingTomatoBehaviour : MonoBehaviour, IPooledObject, IPausable 
    {
        private bool initValues = true;
        public Pooltype pooltype;
        public Pooltype Pooltype { get => pooltype; set => pooltype = value; }
        public bool InitValues => initValues;
        public GameObject objective;
        public float speed;
        public float effectTime = 3f;
        public Vector3 randomRotation;
        private bool _isPaused = false;
        [Tooltip("Percent between 0.0 and 1.0")]
        [Range(0f, 1f)]
        [SerializeField] private float percentDebuffSpeed = 0.5f;
        [Tooltip("Percent between 0.0 and 1.0")]
        [Range(0f, 1f)]
        [SerializeField] private float percentDebuffWeight = 0.8f;

        public virtual void InitializeValues()
        {
            
        }

        void OnEnable()
        {
            PauseManager.TryRegisterPausable(this);
        }

        void OnDisable()
        {
            if (PauseManager.HasInstance)
            {
                PauseManager.TryUnregisterPausable(this);
            }
        }

        void Update()
        {
            if (_isPaused)
                return;

            if (objective != null)
            {
                Vector3 direction = (objective.transform.position - transform.position).normalized;
                transform.position += direction * speed * Time.deltaTime;
                transform.Rotate(randomRotation * Time.deltaTime);
            }
            else
            {
                ObjectPoolManager.Instance.DeactivatePooledObject(this, gameObject);
            }
        }
        void OnTriggerEnter(Collider other)
        {
            //si el objetivo es el player quitara la alerta, independientemente de si a colisionado con otro objeto
            if(objective == LevelController.Instance.LocalPlayer)
            {
                IngameEventsManager.Instance.RemoveAlert();
            }

            
            if (other.gameObject.layer == LayerMask.NameToLayer("Characters"))
            {
                if (other.TryGetComponent(out CarImpactHandler otherCarImpactHandler))
                {
                    if(!otherCarImpactHandler.HandleIfTomatoEffect())
                    {
                        ObjectPoolManager.Instance.DeactivatePooledObject(this, gameObject);

                    } else
                    {
                        EffectOnCharacter(other);
                    }
                }
            }
        }
        private void EffectOnCharacter(Collider other)
        {
            var audioSettings = AudioPresentationProfile.Load().Abilities;
            GameplayAudio.Play(GameAudioCues.SpecialAbilityEventsTomatoImpactSFX, transform.position, audioSettings.TomatoImpactVolume);
            GameplayAudio.Play(GameAudioCues.CommonTomatoSplat, transform.position, audioSettings.TomatoSplatVolume);
            if (other.gameObject == LevelController.Instance.LocalPlayer)
            {
                HUDManager.Instance.UpdateUIEffect(UIDynamicElementType.BAD_EFFECTS, ResourcesManager.Instance.GetResourcesSprite(ScreenEffects.TOMATO_EFFECT), effectTime);
            }
            else
            {
                StatsController stats = other.GetComponentInChildren<StatsController>();
                stats.TemporalProductStat(Stats.MAX_SPEED, percentDebuffSpeed, effectTime);
                stats.TemporalProductStat(Stats.WEIGHT, percentDebuffWeight, effectTime);
                //todo efect on IA
            }
            
            ObjectPoolManager.Instance.DeactivatePooledObject(this, gameObject);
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
