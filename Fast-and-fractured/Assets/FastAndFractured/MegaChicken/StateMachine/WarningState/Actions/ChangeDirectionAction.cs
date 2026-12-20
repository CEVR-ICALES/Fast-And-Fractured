using FastAndFractured;
using UnityEngine;
using Utilities;

namespace StateMachine
{
    [CreateAssetMenu(fileName = "ChangeDirectionAction", menuName = "MegaChickenStateMachine/Actions/ChangeDirectionAction")]
    public class ChangeDirectionAction : Action
    {
        public override void Act(Controller controller)
        {
            // controller.GetBehaviour<ChickenBrain>().CheckIfJumpEnded();
        }
    }
}
