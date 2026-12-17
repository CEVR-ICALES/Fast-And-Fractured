using Enums;
using UnityEngine;

namespace FastAndFractured
{
    public class MariaAntoniaCarImpactHandler : CarImpactHandler
    {

        private MariaAntoniaUniqueAbility _uniqueAbilityController;

        private void Awake()
        {
            _uniqueAbilityController = gameObject.GetComponent<MariaAntoniaUniqueAbility>();
        }

        public override ModifiedCarState CheckForModifiedCarState()
        {
            return ModifiedCarState.SUPER_MARIA_ANTONIA;
        }

        public override void OnHasPushedOtherCar(PhysicsBehaviour carPhysicsBehaviour)
        {
            if (_uniqueAbilityController.IsAbilityActive)
            {
                _uniqueAbilityController.ConsumeCroquette();
            }
        }

        public override void OnHasBeenPushed(PhysicsBehaviour carPhysicsBehaviour)
        {
            if (_uniqueAbilityController.IsAbilityActive)
            {
                _uniqueAbilityController.ConsumeCroquette();
            }
        }
    }
}

