using UnityEngine;
using FastAndFractured;

namespace StateMachine
{
    [CreateAssetMenu(fileName = nameof(IsChickenGoingToFlyDecision), menuName = "MegaChickenStateMachine/Decisions/IsChickenGoingToFlyDecision")]
    public class IsChickenGoingToFlyDecision : Decision
    {
        public override bool Decide(Controller controller)
        {
            // return controller.GetBehaviour<ChickenBrain>().IsLayingEgg;
        }
    }
}
