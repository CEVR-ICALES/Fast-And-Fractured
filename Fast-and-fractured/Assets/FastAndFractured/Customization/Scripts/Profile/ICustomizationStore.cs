namespace FastAndFractured.Customization
{
    public interface ICustomizationStore
    {
        CustomizationProfile Load();
        void Save(CustomizationProfile profile);
    }
}
