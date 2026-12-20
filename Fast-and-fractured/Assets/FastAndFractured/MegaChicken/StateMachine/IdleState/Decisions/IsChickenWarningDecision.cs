using UnityEngine;
using FastAndFractured;

namespace StateMachine
{
    [CreateAssetMenu(fileName = nameof(IsChickenWarningDecision), menuName = "MegaChickenStateMachine/Decisions/IsChickenWarningDecision")]
    public class IsChickenWarningDecision : Decision
    {
        public override bool Decide(Controller controller)
        {
            // return controller.GetBehaviour<ChickenBrain>().IsWarning;
        }
    }
}
