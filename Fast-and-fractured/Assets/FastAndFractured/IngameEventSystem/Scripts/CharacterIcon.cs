using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Utilities;
using Enums;
using FastAndFractured;
using FastAndFractured.Customization;
namespace FastAndFractured
{
    public class CharacterIcon : AbstractAutoInitializableMonoBehaviour
    {
        public GameObject Character { get=> _character; }
        private GameObject _character;

        [SerializeField] private Image _characterIconImg;
        [SerializeField] private GameObject _characterIconDeadEffect;
        [SerializeField] private GameObject _characterIconUltEffect;

        private string _characterCode;
        private CustomizationRig _rig;

        protected override void Construct()
        { 
            _characterIconImg = GetComponent<Image>();
            _characterIconDeadEffect = transform.GetChild(0).gameObject;
        }

        private void OnDestroy() => ListenToRig(null);

        public void SetCharacterIcon(GameObject characterReceived, string characterCode)
        {
            _character = characterReceived;
            _characterCode = characterCode;
            ListenToRig(_character != null ? _character.GetComponentInChildren<CustomizationRig>(true) : null);
            RefreshSprite();
        }

        private void ListenToRig(CustomizationRig rig)
        {
            if (_rig != null) _rig.Changed -= RefreshSprite;
            _rig = rig;
            if (_rig != null) _rig.Changed += RefreshSprite;
        }

        private void RefreshSprite()
        {
            if (_character == null) return;
            if (_characterIconImg == null) _characterIconImg = GetComponent<Image>();
            _characterIconImg.sprite = ResourcesManager.Instance.GetResourcesSprite(CustomizationSprites.KeyFor(_character, _characterCode));
        }

        public void SetPlayerDeadIconIsActive(bool isActive)
        {
            if(_characterIconDeadEffect != null && _character != null)
            {
                _characterIconDeadEffect.SetActive(isActive);
            }
        }

        public void SetPlayerUltIconIsActive(bool isActive, float timeInScreen)
        {
            if(_characterIconUltEffect != null && _character != null)
            {
                _characterIconUltEffect.SetActive(isActive);
            }

            if (timeInScreen > 0f)
            {
                TimerSystem.Instance.CreateTimer(timeInScreen, onTimerDecreaseComplete: () =>
                {
                    if(_characterIconUltEffect != null && _character != null)
                    {
                        _characterIconUltEffect.SetActive(!isActive);
                    }
                });
            }
        }
    }
}
