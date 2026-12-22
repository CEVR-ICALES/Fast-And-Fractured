using FastAndFractured;
using UnityEngine;

public class UniqueCarmeComponentsToInstall : UniqueCharacterComponentsToInstall
{
    [SerializeField] private GameObject goldenMCChickenPrefab;
    [SerializeField] private CarmeUniqueAbility carmeUniqueAbility;
    [SerializeField] private PushShootHandle pushShootHandle;

    private const string GOLDEN_CARMEN_NAMECODE = "Carme_2";
    public override void InstallCharacterUniqueComponent(string nameCode)
    {
        if (nameCode == GOLDEN_CARMEN_NAMECODE)
        {
            if (carmeUniqueAbility == null)
            {
                carmeUniqueAbility = GetComponent<CarmeUniqueAbility>();
            }

            if (pushShootHandle == null)
            {
                pushShootHandle = GetComponentInChildren<PushShootHandle>();
            }

            carmeUniqueAbility.chickenPrefab = goldenMCChickenPrefab;
            pushShootHandle.Pooltype = Enums.Pooltype.PUSH_BULLET_GOLDENCHICKEN;
        }
    }
}
