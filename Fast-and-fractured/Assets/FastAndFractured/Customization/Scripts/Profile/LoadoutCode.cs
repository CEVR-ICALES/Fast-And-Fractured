using System.Text;

namespace FastAndFractured.Customization
{
    public static class LoadoutCode
    {
        public const char ENTRY_SEPARATOR = '|';
        public const char PAIR_SEPARATOR = ':';

        public static string Write(CustomizationPreset preset)
        {
            if (preset == null) return string.Empty;
            var code = new StringBuilder();
            foreach (CustomizationPreset.Entry entry in preset.Entries)
            {
                if (code.Length > 0) code.Append(ENTRY_SEPARATOR);
                code.Append(entry.slot).Append(PAIR_SEPARATOR).Append(entry.item);
            }
            return code.ToString();
        }

        public static CustomizationPreset Read(string code)
        {
            var preset = new CustomizationPreset();
            if (string.IsNullOrEmpty(code)) return preset;
            foreach (string pair in code.Split(ENTRY_SEPARATOR))
            {
                int at = pair.IndexOf(PAIR_SEPARATOR);
                if (at <= 0 || at == pair.Length - 1) continue;
                preset.Set(pair.Substring(0, at), pair.Substring(at + 1));
            }
            return preset;
        }

        public static bool IsValidId(string id) =>
            !string.IsNullOrEmpty(id) && id.IndexOf(ENTRY_SEPARATOR) < 0 && id.IndexOf(PAIR_SEPARATOR) < 0;
    }
}
