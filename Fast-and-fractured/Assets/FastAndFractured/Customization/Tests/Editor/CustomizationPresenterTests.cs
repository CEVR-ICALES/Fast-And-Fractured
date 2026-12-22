using System.Collections.Generic;
using FastAndFractured.Customization;
using NUnit.Framework;

namespace FastAndFractured.Tests
{
    public sealed class CustomizationPresenterTests
    {
        private CustomizationTestKit _kit;
        private CustomizationProfile _profile;
        private UnlockLedger _ledger;
        private PresetBook _book;
        private MaterialSkinItem _pepeDefault;
        private MaterialSkinItem _pepeGold;
        private AttachmentItem _pepeHat;
        private AttachmentItem _pepeFlag;
        private CustomizationPresenter _presenter;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _kit = new CustomizationTestKit();
            _pepeDefault = _kit.Skin("Pepe.CharacterSkin.0", _kit.Pepe, _kit.CharacterSkin, true);
            _pepeGold = _kit.Skin("Pepe.CharacterSkin.2", _kit.Pepe, _kit.CharacterSkin, false, _kit.Golden);
            _kit.Skin("Carme.CharacterSkin.0", _kit.Carme, _kit.CharacterSkin, true);
            _pepeHat = _kit.Accessory("Pepe.Hat", _kit.Pepe, null, _kit.Head);
            _pepeFlag = _kit.Accessory("Pepe.Flag", _kit.Pepe, null, _kit.VehicleTop);
            _profile = new CustomizationProfile();
            _ledger = new UnlockLedger(_profile, null);
            _book = new PresetBook(_profile, _ledger, _kit.Catalog, null);
            RewardTable rewards = _kit.Rewards((3, _pepeGold), (2, _pepeHat));
            _presenter = new CustomizationPresenter(_kit.Catalog, _ledger, _book, rewards, new[] { CustomizationTestKit.PEPE, CustomizationTestKit.CARME });
            _changes = 0;
            _presenter.Changed += () => _changes++;
        }

        [TearDown]
        public void TearDown() => _kit.Dispose();

        [Test]
        public void ItOpensOnTheFirstCharacterItsSelectedPresetAndTheFirstCharacterSlot()
        {
            _book.Select(CustomizationTestKit.CARME, 2);

            _presenter.SelectCharacter(CustomizationTestKit.CARME);

            Assert.AreEqual(CustomizationTestKit.CARME, _presenter.Character);
            Assert.AreEqual(2, _presenter.PresetIndex);
            Assert.AreEqual(CustomizationCategory.CHARACTER, _presenter.Category);
            Assert.AreSame(_kit.CharacterSkin, _presenter.Slot);
            Assert.AreEqual("Carme_2", _presenter.CurrentCode);
        }

        [Test]
        public void LockedItemsShowTheLevelThatGivesThem()
        {
            List<CustomizationPresenter.ItemEntry> items = _presenter.Items();

            Assert.AreEqual(2, items.Count);
            Assert.IsTrue(items[0].unlocked && items[0].equipped);
            Assert.AreSame(_pepeGold, items[1].item);
            Assert.IsFalse(items[1].unlocked);
            Assert.AreEqual(3, items[1].unlockLevel);
        }

        [Test]
        public void OptionalSlotsOfferNothing()
        {
            _presenter.SelectSlot(_kit.Head);

            List<CustomizationPresenter.ItemEntry> items = _presenter.Items();

            Assert.IsNull(items[0].item);
            Assert.IsTrue(items[0].equipped);
            Assert.AreSame(_pepeHat, items[1].item);
        }

        [Test]
        public void OnlyUnlockedItemsCanBeEquipped()
        {
            _presenter.SelectSlot(_kit.Head);

            Assert.IsFalse(_presenter.Equip(_pepeHat));
            _ledger.Grant(_pepeHat);
            Assert.IsTrue(_presenter.Equip(_pepeHat));

            Assert.AreEqual("Pepe.Hat", _book.Resolve(CustomizationTestKit.PEPE, _presenter.PresetIndex).ItemIn(_kit.Head.Id));
            Assert.IsTrue(_presenter.Items()[1].equipped);
            Assert.IsTrue(_presenter.Equip(null));
            Assert.IsTrue(_presenter.Items()[0].equipped);
        }

        [Test]
        public void ChoosingAPresetMakesItTheOneToPlay()
        {
            _presenter.SelectPreset(1);

            Assert.AreEqual(1, _book.SelectedIndex(CustomizationTestKit.PEPE));
            Assert.AreEqual(1, _changes);
            _presenter.SelectPreset(5);
            Assert.AreEqual(1, _presenter.PresetIndex);
        }

        [Test]
        public void TheVehicleCategoryListsOnlyVehicleSlots()
        {
            _presenter.SelectCategory(CustomizationCategory.VEHICLE);

            CollectionAssert.AreEqual(new[] { _kit.VehicleTop }, _presenter.SlotsInCategory());
            Assert.AreSame(_pepeFlag, _presenter.Items()[1].item);
            _presenter.SelectSlot(_kit.Head);
            Assert.AreSame(_kit.VehicleTop, _presenter.Slot);
        }

        [Test]
        public void AnEmptyCategoryHasNoSlotAndNoItems()
        {
            _presenter.SelectCategory(CustomizationCategory.EXTRAS);

            Assert.IsNull(_presenter.Slot);
            CollectionAssert.IsEmpty(_presenter.Items());
        }
    }
}
