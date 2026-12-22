using UnityEngine;
namespace FastAndFractured
{
    public class ChickenKillWhenLanding : MonoBehaviour
    {
        private ChickenBrain _brain;
        void Start()
        {
            _brain = GetComponentInParent<ChickenBrain>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (_brain.IsFlying)
            {
                if (other.TryGetComponent<StatsController>(out StatsController statsController))
                {
                    statsController.Dead();
                }
            }
        }
    }
}