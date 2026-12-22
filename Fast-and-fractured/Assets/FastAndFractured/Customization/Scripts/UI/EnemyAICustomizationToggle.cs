using UnityEngine;
using UnityEngine.UI;

namespace FastAndFractured.Customization
{
    [RequireComponent(typeof(Toggle))]
    public sealed class EnemyAICustomizationToggle : MonoBehaviour
    {
        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();
            _toggle.onValueChanged.AddListener(OnToggled);
        }

        private void OnEnable() => _toggle.SetIsOnWithoutNotify(EnemyAICustomization.Enabled);

        private void OnDestroy() => _toggle.onValueChanged.RemoveListener(OnToggled);

        private static void OnToggled(bool isOn) => EnemyAICustomization.Enabled = isOn;
    }
}
