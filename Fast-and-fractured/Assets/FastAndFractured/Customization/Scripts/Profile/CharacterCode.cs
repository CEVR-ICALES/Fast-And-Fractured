using System.Globalization;

namespace FastAndFractured.Customization
{
    public static class CharacterCode
    {
        public static string Of(string character, int preset) =>
            character + LevelConstants.DELIMITER_CHAR_FOR_CHARACTER_NAMES_CODE + preset.ToString(CultureInfo.InvariantCulture);

        public static string CharacterOf(string code) => LevelUtilities.ParseCharacterNameFromCode(code);

        public static int PresetOf(string code)
        {
            LevelUtilities.ParseCharacterNameCode(code, out _, out int preset);
            return preset < 0 ? 0 : preset;
        }
    }
}
