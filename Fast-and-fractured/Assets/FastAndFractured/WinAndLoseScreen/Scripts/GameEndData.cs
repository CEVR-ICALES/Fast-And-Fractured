using System.Collections;
using System.Collections.Generic;
using FastAndFractured.Progression;
using UnityEngine;
namespace FastAndFractured
{
    [CreateAssetMenu(fileName = "GameEndData", menuName = "GameEndData", order = 1)]
    public class GameEndData : ScriptableObject
    {
        [System.NonSerialized] public PlayerProgression.Award? xpAward;
        public bool isWin;
        public string totalDamageDealt;
        public string totalDamageTaken;
        public string totalDistanceTraveled;
        public GameObject finalAnimation;
        public string finalAnimationLoadout;
        public int sceneBuildIndex;
        public string killCount;
    }
}
