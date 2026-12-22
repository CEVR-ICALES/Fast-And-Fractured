using System;
using UnityEngine;

namespace FastAndFractured.Customization
{
    public sealed class PlayerPrefsCustomizationStore : ICustomizationStore
    {
        public const string PREFS_KEY = "Customization_Profile";

        public CustomizationProfile Load()
        {
            string json = PlayerPrefs.GetString(PREFS_KEY, string.Empty);
            if (string.IsNullOrEmpty(json)) return new CustomizationProfile();
            try
            {
                return JsonUtility.FromJson<CustomizationProfile>(json) ?? new CustomizationProfile();
            }
            catch (ArgumentException)
            {
                return new CustomizationProfile();
            }
        }

        public void Save(CustomizationProfile profile)
        {
            PlayerPrefs.SetString(PREFS_KEY, JsonUtility.ToJson(profile));
            PlayerPrefs.Save();
        }
    }
}
