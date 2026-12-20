using FastAndFractured;
using UnityEngine;
using Utilities;

namespace StateMachine
{
    [CreateAssetMenu(fileName = "RunToSelectedPointAction", menuName = "MegaChickenStateMachine/Actions/RunToSelectedPointAction")]
    public class RunToSelectedPointAction : Action
    {
        public override void Act(Controller controller)
        {
            // controller.GetBehaviour<ChickenBrain>().CheckIfJumpEnded();
        }
    }
}
