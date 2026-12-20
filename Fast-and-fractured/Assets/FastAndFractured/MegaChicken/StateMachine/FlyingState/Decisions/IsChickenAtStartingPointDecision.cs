using UnityEngine;
using FastAndFractured;

namespace StateMachine
{
    [CreateAssetMenu(fileName = nameof(IsChickenAtStartingPointDecision), menuName = "MegaChickenStateMachine/Decisions/IsChickenAtStartingPointDecision")]
    public class IsChickenAtStartingPointDecision : Decision
    {
        public override bool Decide(Controller controller)
        {
            // return controller.GetBehaviour<ChickenBrain>().IsLayingEgg;
        }
    }
}
