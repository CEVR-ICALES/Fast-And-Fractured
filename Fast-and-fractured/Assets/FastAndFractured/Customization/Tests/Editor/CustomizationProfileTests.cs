using System.Collections.Generic;
using FastAndFractured.Customization;
using NUnit.Framework;

namespace FastAndFractured.Tests
{
    public sealed class CustomizationProfileTests
    {
        private CustomizationTestKit _kit;
        private CustomizationProfile _profile;
        private UnlockLedger _ledger;
        private PresetBook _book;
        private int _saves;
        private MaterialSkinItem _pepeDefault;
        private MaterialSkinItem _pepeGold;
        private MaterialSkinItem _carmeDefault;
        private AttachmentItem _pepeHat;

        [SetUp]
        public void SetUp()
        {
            _kit = new CustomizationTestKit();
            _pepeDefault = _kit.Skin("Pepe.CharacterSkin.0", _kit.Pepe, _kit.CharacterSkin, true);
            _pepeGold = _kit.Skin("Pepe.CharacterSkin.2", _kit.Pepe, _kit.CharacterSkin, false, _kit.Golden);
            _carmeDefault = _kit.Skin("Carme.CharacterSkin.0", _kit.Carme, _kit.CharacterSkin, true);
            _pepeHat = _kit.Accessory("Pepe.Hat", _kit.Pepe, null, _kit.Head);
            _profile = new CustomizationProfile();
            _saves = 0;
            _ledger = new UnlockLedger(_profile, () => _saves++);
            _book = new PresetBook(_profile, _ledger, _kit.Catalog, () => _saves++);
        }

        [TearDown]
        public void TearDown() => _kit.Dispose();

        [Test]
        public void TheCatalogFindsSlotsAndItemsById()
        {
            Assert.AreSame(_kit.Head, _kit.Catalog.Slot("CharacterHead"));
            Assert.AreSame(_pepeGold, _kit.Catalog.Item("Pepe.CharacterSkin.2"));
            Assert.IsNull(_kit.Catalog.Item("Nope"));
            Assert.IsNull(_kit.Catalog.Slot(null));
        }

        [Test]
        public void EveryUnlockBelongsToOneCharacterAndItsSlots()
        {
            var pepeSkins = new List<CustomizationItem>(_kit.Catalog.ItemsFor(CustomizationTestKit.PEPE, _kit.CharacterSkin));

            CollectionAssert.AreEquivalent(new CustomizationItem[] { _pepeDefault, _pepeGold }, pepeSkins);
            CollectionAssert.IsEmpty(_kit.Catalog.ItemsFor(CustomizationTestKit.CARME, _kit.Head));
            Assert.AreSame(_carmeDefault, _kit.Catalog.DefaultFor(CustomizationTestKit.CARME, _kit.CharacterSkin));
        }

        [Test]
        public void TheCategoriesGroupTheSlots()
        {
            CollectionAssert.AreEqual(new[] { _kit.CharacterSkin, _kit.Head }, new List<CustomizationSlot>(_kit.Catalog.SlotsIn(CustomizationCategory.CHARACTER)));
            CollectionAssert.AreEqual(new[] { _kit.VehicleTop }, new List<CustomizationSlot>(_kit.Catalog.SlotsIn(CustomizationCategory.VEHICLE)));
        }

        [Test]
        public void DefaultItemsAreAlwaysUnlocked()
        {
            Assert.IsTrue(_ledger.IsUnlocked(_pepeDefault));
            Assert.IsFalse(_ledger.IsUnlocked(_pepeGold));
        }

        [Test]
        public void AnItemIsGrantedOnce()
        {
            var unlocked = new List<UnlockableItem>();
            _ledger.Unlocked += unlocked.Add;

            Assert.IsTrue(_ledger.Grant(_pepeGold));
            Assert.IsFalse(_ledger.Grant(_pepeGold));
            Assert.IsFalse(_ledger.Grant(_pepeDefault));

            CollectionAssert.AreEqual(new[] { _pepeGold }, unlocked);
            CollectionAssert.AreEqual(new[] { "Pepe.CharacterSkin.2" }, _profile.Unlocked);
            Assert.AreEqual(1, _saves);
        }

        [Test]
        public void GrantingManyOnlyReportsTheNewOnes()
        {
            _ledger.Grant(_pepeGold);

            List<UnlockableItem> granted = _ledger.GrantAll(new UnlockableItem[] { _pepeGold, _pepeHat, _pepeDefault, null });

            CollectionAssert.AreEqual(new[] { _pepeHat }, granted);
        }

        [Test]
        public void AnEmptyPresetWearsTheDefaults()
        {
            CustomizationPreset preset = _book.Resolve(CustomizationTestKit.PEPE, 1);

            Assert.AreEqual("Pepe.CharacterSkin.0", preset.ItemIn("CharacterSkin"));
            Assert.IsNull(preset.ItemIn("CharacterHead"));
        }

        [Test]
        public void OnlyUnlockedItemsOfTheCharacterInTheirSlotCanBeEquipped()
        {
            Assert.IsFalse(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.CharacterSkin, _pepeGold));
            Assert.IsFalse(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.CharacterSkin, _carmeDefault));
            _ledger.Grant(_pepeHat);
            Assert.IsFalse(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.CharacterSkin, _pepeHat));
            Assert.IsFalse(_book.Equip(CustomizationTestKit.PEPE, 3, _kit.Head, _pepeHat));

            Assert.IsTrue(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.Head, _pepeHat));
            Assert.AreEqual("Pepe.Hat", _book.Resolve(CustomizationTestKit.PEPE, 0).ItemIn("CharacterHead"));
        }

        [Test]
        public void ARequiredSlotCannotBeEmptiedButAnAccessoryCanBeTakenOff()
        {
            _ledger.Grant(_pepeHat);
            _book.Equip(CustomizationTestKit.PEPE, 0, _kit.Head, _pepeHat);

            Assert.IsFalse(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.CharacterSkin, null));
            Assert.IsTrue(_book.Equip(CustomizationTestKit.PEPE, 0, _kit.Head, null));
            Assert.IsNull(_book.Resolve(CustomizationTestKit.PEPE, 0).ItemIn("CharacterHead"));
        }

        [Test]
        public void EachPresetKeepsItsOwnItems()
        {
            _ledger.Grant(_pepeGold);
            _book.Equip(CustomizationTestKit.PEPE, 2, _kit.CharacterSkin, _pepeGold);

            Assert.AreEqual("Pepe.CharacterSkin.0", _book.Resolve(CustomizationTestKit.PEPE, 0).ItemIn("CharacterSkin"));
            Assert.AreEqual("Pepe.CharacterSkin.2", _book.Resolve(CustomizationTestKit.PEPE, 2).ItemIn("CharacterSkin"));
        }

        [Test]
        public void TheSelectedPresetIsRememberedPerCharacter()
        {
            _book.Select(CustomizationTestKit.PEPE, 2);
            _book.Select(CustomizationTestKit.CARME, 9);

            Assert.AreEqual(2, _book.SelectedIndex(CustomizationTestKit.PEPE));
            Assert.AreEqual(2, _book.SelectedIndex(CustomizationTestKit.CARME));
            Assert.AreEqual(0, _book.SelectedIndex("Josefino"));
        }

        [Test]
        public void ALostItemFallsBackToTheDefault()
        {
            _ledger.Grant(_pepeGold);
            _book.Equip(CustomizationTestKit.PEPE, 0, _kit.CharacterSkin, _pepeGold);
            _profile.Unlocked.Clear();

            Assert.AreEqual("Pepe.CharacterSkin.0", _book.Resolve(CustomizationTestKit.PEPE, 0).ItemIn("CharacterSkin"));
        }

        [Test]
        public void AnotherPlayersLoadoutKeepsItemsThisPlayerDoesNotOwn()
        {
            string loadout = "CharacterSkin:Pepe.CharacterSkin.2|CharacterHead:Carme.CharacterSkin.0|Unknown:Pepe.Hat";

            CustomizationPreset preset = _book.Sanitize(CustomizationTestKit.PEPE, LoadoutCode.Read(loadout), false);

            Assert.AreEqual("Pepe.CharacterSkin.2", preset.ItemIn("CharacterSkin"));
            Assert.IsNull(preset.ItemIn("CharacterHead"));
            Assert.IsNull(preset.ItemIn("Unknown"));
        }

        [Test]
        public void ALoadoutSurvivesTheTrip()
        {
            var preset = new CustomizationPreset();
            preset.Set("CharacterSkin", "Pepe.CharacterSkin.2");
            preset.Set("CharacterHead", "Pepe.Hat");

            CustomizationPreset back = LoadoutCode.Read(LoadoutCode.Write(preset));

            Assert.IsTrue(preset.SameAs(back));
            Assert.AreEqual(0, LoadoutCode.Read("garbage||:x|y:").Entries.Count);
            Assert.IsFalse(LoadoutCode.IsValidId("a|b"));
            Assert.IsFalse(LoadoutCode.IsValidId("a:b"));
            Assert.IsTrue(LoadoutCode.IsValidId("Pepe.Hat"));
        }

        [Test]
        public void TheCharacterCodeCarriesThePreset()
        {
            Assert.AreEqual("Pepe_2", CharacterCode.Of("Pepe", 2));
            Assert.AreEqual(2, CharacterCode.PresetOf("Pepe_2"));
            Assert.AreEqual(0, CharacterCode.PresetOf("Pepe"));
            Assert.AreEqual("Pepe", CharacterCode.CharacterOf("Pepe_2"));
        }

        [Test]
        public void LevelsGiveTheirRewards()
        {
            RewardTable table = _kit.Rewards((2, _pepeHat), (5, _pepeGold));

            CollectionAssert.IsEmpty(new List<UnlockableItem>(table.UpTo(1)));
            CollectionAssert.AreEqual(new[] { _pepeHat }, new List<UnlockableItem>(table.UpTo(4)));
            CollectionAssert.AreEqual(new UnlockableItem[] { _pepeHat, _pepeGold }, new List<UnlockableItem>(table.UpTo(50)));
            Assert.AreEqual(5, table.LevelOf(_pepeGold));
            Assert.AreEqual(RewardTable.NO_LEVEL, table.LevelOf(_pepeDefault));
        }

        [Test]
        public void TheNextRewardLevelIsTheLowestAboveTheCurrentOne()
        {
            RewardTable table = _kit.Rewards((5, _pepeGold), (2, _pepeHat), (5, null));

            Assert.AreEqual(2, table.NextLevelAbove(1));
            Assert.AreEqual(5, table.NextLevelAbove(2));
            Assert.AreEqual(RewardTable.NO_LEVEL, table.NextLevelAbove(5));
            CollectionAssert.AreEqual(new[] { 2, 5 }, new List<int>(table.Levels()));
            CollectionAssert.AreEqual(new[] { _pepeGold }, new List<UnlockableItem>(table.ItemsAt(5)));
        }

        [Test]
        public void TheOldSkinsBecomePresets()
        {
            var pieces = new Dictionary<string, int> { { "Pepe_1", 3 }, { "Pepe_2", LegacySkins.FULLY_UNLOCKED_PIECES } };
            LegacySkins.MigrateSelection(_profile, "Pepe_2");

            LegacySkins.Migrate(_profile, _kit.Catalog, new[] { CustomizationTestKit.PEPE }, key => pieces.TryGetValue(key, out int value) ? value : 0);

            CollectionAssert.AreEqual(new[] { "Pepe.CharacterSkin.2" }, _profile.Unlocked);
            Assert.AreEqual("Pepe.CharacterSkin.2", _book.Resolve(CustomizationTestKit.PEPE, 2).ItemIn("CharacterSkin"));
            Assert.AreEqual("Pepe.CharacterSkin.0", _book.Resolve(CustomizationTestKit.PEPE, 1).ItemIn("CharacterSkin"));
            Assert.AreEqual(2, _book.SelectedIndex(CustomizationTestKit.PEPE));
            Assert.IsTrue(_profile.LegacyMigrated);
        }

        [Test]
        public void TheOldSkinsAreMigratedOnlyOnce()
        {
            _profile.LegacyMigrated = true;

            LegacySkins.Migrate(_profile, _kit.Catalog, new[] { CustomizationTestKit.PEPE }, key => LegacySkins.FULLY_UNLOCKED_PIECES);

            CollectionAssert.IsEmpty(_profile.Unlocked);
        }

        [Test]
        public void TheProfileIsSavedAndLoadedBack()
        {
            var store = new CustomizationTestKit.MemoryStore();
            PlayerCustomization.Use(store, _kit.Catalog);
            try
            {
                PlayerCustomization.Ledger.Grant(_pepeHat);
                PlayerCustomization.Presets.Equip(CustomizationTestKit.PEPE, 1, _kit.Head, _pepeHat);
                PlayerCustomization.Presets.Select(CustomizationTestKit.PEPE, 1);
                PlayerCustomization.Use(store, _kit.Catalog);

                Assert.IsTrue(PlayerCustomization.Ledger.IsUnlocked(_pepeHat));
                Assert.AreEqual("Pepe_1", PlayerCustomization.SelectedCode(CustomizationTestKit.PEPE));
                Assert.AreEqual("Pepe.Hat", PlayerCustomization.PresetOf("Pepe_1").ItemIn("CharacterHead"));
            }
            finally
            {
                PlayerCustomization.Use(null, null);
            }
        }
    }
}
