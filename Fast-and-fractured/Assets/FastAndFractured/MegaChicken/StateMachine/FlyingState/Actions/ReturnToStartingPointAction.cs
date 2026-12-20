using FastAndFractured;
using UnityEngine;
using Utilities;

namespace StateMachine
{
    [CreateAssetMenu(fileName = "ReturnToStartingPointAction", menuName = "MegaChickenStateMachine/Actions/ReturnToStartingPointAction")]
    public class ReturnToStartingPointAction : Action
    {
        public override void Act(Controller controller)
        {
            // controller.GetBehaviour<ChickenBrain>().CheckIfJumpEnded();
        }
    }
}
