using FastAndFractured;
using UnityEngine;

public class UniqueMariaAntoniaComponentsToInstall : UniqueCharacterComponentsToInstall
{
    [SerializeField]
    private Material hairGILF;
    [SerializeField]
    private Material hairGold;
    [SerializeField] 
    private MariaAntoniaUniqueAbility mariaAntoniaUniqueAbility;

    private const string GILF_MARIAANTONIA_NAMECODE = "MariaAntonia_1"; 
    private const string GOLDEN_MARIAANTONIA_NAMECODE = "MariaAntonia_2";
    public override void InstallCharacterUniqueComponent(string nameCode)
    {
        if (mariaAntoniaUniqueAbility == null)
        {
           mariaAntoniaUniqueAbility = GetComponent<MariaAntoniaUniqueAbility>();
        }
        switch (nameCode)
        {
            case GILF_MARIAANTONIA_NAMECODE:
                mariaAntoniaUniqueAbility.HairMaterial = hairGILF;
                break;
            case GOLDEN_MARIAANTONIA_NAMECODE:
                mariaAntoniaUniqueAbility.HairMaterial = hairGold;
                break;
        }
    }
}
