using FastAndFractured;
using UnityEngine;
using Utilities;

namespace StateMachine
{
    [CreateAssetMenu(fileName = "WarnPlayersAction", menuName = "MegaChickenStateMachine/Actions/WarnPlayersAction")]
    public class WarnPlayersAction : Action
    {
        public override void Act(Controller controller)
        {
            // controller.GetBehaviour<ChickenBrain>().CheckIfJumpEnded();
        }
    }
}
