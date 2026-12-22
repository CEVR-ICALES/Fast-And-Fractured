using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Assets.SimpleLocalization.Scripts;
using FastAndFractured.Customization;
using NUnit.Framework;

namespace FastAndFractured.Tests
{
    public sealed class CustomizationLocalizationTests
    {
        private const string SCRIPTS_FOLDER = "Assets/FastAndFractured/Customization/Scripts";
        private static readonly string[] LANGUAGES = { "English", "Espanol", "Catala" };
        private static readonly Regex KEY_USE = new Regex("\"(Customization\\.[A-Za-z0-9_.]+)\"");

        [Test]
        public void EveryCustomizationTextIsTranslated()
        {
            LocalizationManager.Dictionary.Clear();
            LocalizationManager.Read();
            var keys = new SortedSet<string>();
            foreach (string file in Directory.GetFiles(SCRIPTS_FOLDER, "*.cs", SearchOption.AllDirectories))
                foreach (Match match in KEY_USE.Matches(File.ReadAllText(file)))
                    if (!match.Groups[1].Value.EndsWith(".")) keys.Add(match.Groups[1].Value);
            foreach (CustomizationCategory category in System.Enum.GetValues(typeof(CustomizationCategory)))
                keys.Add("Customization.Category." + category);
            CustomizationCatalog catalog = CustomizationCatalog.Load();
            foreach (CustomizationSlot slot in catalog.Slots)
                if (slot != null) keys.Add(slot.DisplayNameKey);
            foreach (UnlockableItem item in catalog.Items)
                if (item != null) keys.Add(item.DisplayNameKey);

            var missing = new List<string>();
            foreach (string key in keys)
                foreach (string language in LANGUAGES)
                    if (!LocalizationManager.Dictionary.TryGetValue(language, out var texts) || !texts.TryGetValue(key, out string text) || string.IsNullOrEmpty(text))
                        missing.Add($"{key} ({language})");
            CollectionAssert.IsEmpty(missing, "Add them to Menu.csv (and the Menu tab of the Google sheet)");
        }

        [Test]
        public void SummaryNamesTheOwnersOnlyWhenNotEveryCharacterGetsIt()
        {
            var kit = new CustomizationTestKit();
            try
            {
                CharacterData mariaAntonia = kit.Character("MariaAntonia");
                UnlockableItem pepeHalo = Named(kit.Accessory("Pepe.Halo", kit.Pepe, null, kit.Head));
                UnlockableItem carmeHalo = Named(kit.Accessory("Carme.Halo", kit.Carme, null, kit.Head));
                UnlockableItem mariaAntoniaHalo = Named(kit.Accessory("MariaAntonia.Halo", mariaAntonia, null, kit.Head));
                string halo = CustomizationText.NameOf(pepeHalo);

                Assert.AreEqual(halo, CustomizationText.Summary(new[] { pepeHalo, carmeHalo, mariaAntoniaHalo }, 3));
                Assert.AreEqual($"{halo} (Pepe, Maria Antonia)", CustomizationText.Summary(new[] { pepeHalo, mariaAntoniaHalo }, 3));
            }
            finally
            {
                kit.Dispose();
            }
        }

        private static UnlockableItem Named(UnlockableItem item)
        {
            var so = new UnityEditor.SerializedObject(item);
            so.FindProperty("displayNameKey").stringValue = "Customization.Item.Halo";
            so.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }
    }
}
