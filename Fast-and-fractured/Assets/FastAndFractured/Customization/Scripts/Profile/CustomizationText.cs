using System.Collections.Generic;
using System.Text;
using Assets.SimpleLocalization.Scripts;

namespace FastAndFractured.Customization
{
    public static class CustomizationText
    {
        public const string LIST_SEPARATOR = ", ";

        public static string NameOf(CustomizationSlot slot) => slot == null ? string.Empty : LocalizationManager.Localize(slot.DisplayNameKey);

        public static string NameOf(UnlockableItem item)
        {
            if (item == null) return string.Empty;
            string name = LocalizationManager.Localize(item.DisplayNameKey);
            if (!(item is MaterialSkinItem skin)) return name;
            foreach (CustomizationSlot slot in skin.Slots)
                return $"{NameOf(slot)}: {name}";
            return name;
        }

        public static string CharacterLabel(string character)
        {
            if (string.IsNullOrEmpty(character)) return string.Empty;
            var label = new StringBuilder(character.Length + 2);
            for (int i = 0; i < character.Length; i++)
            {
                if (i > 0 && char.IsUpper(character[i]) && char.IsLower(character[i - 1])) label.Append(' ');
                label.Append(character[i]);
            }
            return label.ToString();
        }

        public static string OwnerOf(UnlockableItem item) =>
            item is CustomizationItem customization && customization.Character != null ? customization.Character.CharacterName : string.Empty;

        public static string Summary(IEnumerable<UnlockableItem> items) => Summary(items, CharacterCount(CustomizationCatalog.Load()));

        public static string Summary(IEnumerable<UnlockableItem> items, int characterCount)
        {
            var names = new List<string>();
            var owners = new Dictionary<string, List<string>>();
            if (items != null)
                foreach (UnlockableItem item in items)
                {
                    if (item == null) continue;
                    string name = NameOf(item);
                    if (!owners.TryGetValue(name, out List<string> characters))
                    {
                        owners[name] = characters = new List<string>();
                        names.Add(name);
                    }
                    string owner = OwnerOf(item);
                    if (!string.IsNullOrEmpty(owner) && !characters.Contains(owner)) characters.Add(owner);
                }
            var parts = new List<string>();
            foreach (string name in names)
            {
                List<string> characters = owners[name];
                bool listOwners = characters.Count > 0 && characters.Count < characterCount;
                parts.Add(listOwners ? $"{name} ({string.Join(LIST_SEPARATOR, characters.ConvertAll(CharacterLabel))})" : name);
            }
            return string.Join(LIST_SEPARATOR, parts);
        }

        private static int CharacterCount(CustomizationCatalog catalog)
        {
            if (catalog == null) return int.MaxValue;
            var characters = new HashSet<string>();
            foreach (UnlockableItem item in catalog.Items)
            {
                string owner = OwnerOf(item);
                if (!string.IsNullOrEmpty(owner)) characters.Add(owner);
            }
            return characters.Count;
        }
    }
}
