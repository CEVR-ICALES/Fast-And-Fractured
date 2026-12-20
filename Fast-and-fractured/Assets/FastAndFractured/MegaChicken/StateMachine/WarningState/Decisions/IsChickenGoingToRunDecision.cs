using UnityEngine;
using FastAndFractured;

namespace StateMachine
{
    [CreateAssetMenu(fileName = nameof(IsChickenGoingToRunDecision), menuName = "MegaChickenStateMachine/Decisions/IsChickenGoingToRunDecision")]
    public class IsChickenGoingToRunDecision : Decision
    {
        public override bool Decide(Controller controller)
        {
            // return controller.GetBehaviour<ChickenBrain>().IsLayingEgg;
        }
    }
}
