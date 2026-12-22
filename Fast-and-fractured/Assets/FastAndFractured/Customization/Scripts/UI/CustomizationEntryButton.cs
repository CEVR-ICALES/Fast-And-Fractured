using Enums;
using UnityEngine;
using UnityEngine.UI;

namespace FastAndFractured.Customization
{
    [RequireComponent(typeof(Button))]
    public sealed class CustomizationEntryButton : MonoBehaviour
    {
        public ScreensType returnTo = ScreensType.PLAY_MODE_SELECTION;

        private void Awake() => GetComponent<Button>().onClick.AddListener(Open);

        private void Open() => CustomizationScreen.Open(returnTo, CustomizationScreen.SCREEN_TRANSITION_SECONDS);
    }
}
