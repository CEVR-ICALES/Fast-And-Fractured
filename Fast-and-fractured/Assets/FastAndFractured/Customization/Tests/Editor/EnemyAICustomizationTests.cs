using System.Collections.Generic;
using FastAndFractured.Customization;
using NUnit.Framework;
using UnityEngine;

namespace FastAndFractured.Tests
{
    public sealed class EnemyAICustomizationTests
    {
        private const int ROLLS = 200;

        private CustomizationTestKit _kit;
        private MaterialSkinItem _pepeDefault;
        private MaterialSkinItem _pepeGold;
        private MaterialSkinItem _carmeDefault;
        private AttachmentItem _pepeHat;
        private AttachmentItem _pepeCrown;

        [SetUp]
        public void SetUp()
        {
            _kit = new CustomizationTestKit();
            _pepeDefault = _kit.Skin("Pepe.CharacterSkin.0", _kit.Pepe, _kit.CharacterSkin, true);
            _pepeGold = _kit.Skin("Pepe.CharacterSkin.2", _kit.Pepe, _kit.CharacterSkin, false, _kit.Golden);
            _carmeDefault = _kit.Skin("Carme.CharacterSkin.0", _kit.Carme, _kit.CharacterSkin, true);
            _pepeHat = _kit.Accessory("Pepe.Hat", _kit.Pepe, null, _kit.Head);
            _pepeCrown = _kit.Accessory("Pepe.Crown", _kit.Pepe, null, _kit.Head, _kit.VehicleTop);
            _kit.Accessory("Carme.Bow", _kit.Carme, null, _kit.Head);
        }

        [TearDown]
        public void TearDown() => _kit.Dispose();

        [Test]
        public void RandomRivalsAlwaysWearTheirOwnItemsAndFillRequiredSlots()
        {
            var random = new System.Random(7);
            var ownItems = new HashSet<string> { _pepeDefault.Id, _pepeGold.Id, _pepeHat.Id, _pepeCrown.Id };
            for (int i = 0; i < ROLLS; i++)
            {
                CustomizationPreset preset = EnemyAICustomization.Randomized(CustomizationTestKit.PEPE, _kit.Catalog, random);
                Assert.IsNotNull(preset.ItemIn(_kit.CharacterSkin.Id));
                foreach (CustomizationPreset.Entry entry in preset.Entries)
                    Assert.IsTrue(ownItems.Contains(entry.item), entry.item);
            }
        }

        [Test]
        public void RandomRivalsNeverWearTheSameItemInTwoSlots()
        {
            var random = new System.Random(11);
            for (int i = 0; i < ROLLS; i++)
            {
                CustomizationPreset preset = EnemyAICustomization.Randomized(CustomizationTestKit.PEPE, _kit.Catalog, random);
                string head = preset.ItemIn(_kit.Head.Id);
                if (head != null) Assert.AreNotEqual(head, preset.ItemIn(_kit.VehicleTop.Id));
            }
        }

        [Test]
        public void RandomRivalsVaryTheirSkinsAndSometimesSkipOptionalSlots()
        {
            var random = new System.Random(3);
            var skins = new HashSet<string>();
            int withHead = 0;
            for (int i = 0; i < ROLLS; i++)
            {
                CustomizationPreset preset = EnemyAICustomization.Randomized(CustomizationTestKit.PEPE, _kit.Catalog, random);
                skins.Add(preset.ItemIn(_kit.CharacterSkin.Id));
                if (preset.ItemIn(_kit.Head.Id) != null) withHead++;
            }
            CollectionAssert.AreEquivalent(new[] { _pepeDefault.Id, _pepeGold.Id }, skins);
            Assert.That(withHead, Is.InRange(1, ROLLS - 1));
        }

        [Test]
        public void PlainRivalsWearOnlyTheDefaultSkin()
        {
            CustomizationPreset preset = EnemyAICustomization.Defaults(CustomizationTestKit.CARME, _kit.Catalog);
            Assert.AreEqual(_carmeDefault.Id, preset.ItemIn(_kit.CharacterSkin.Id));
            Assert.IsNull(preset.ItemIn(_kit.Head.Id));
            Assert.IsNull(preset.ItemIn(_kit.VehicleTop.Id));
        }

        [Test]
        public void RivalsAreCustomizedUntilTheOptionIsTurnedOff()
        {
            bool hadValue = PlayerPrefs.HasKey(EnemyAICustomization.ENABLED_KEY);
            int previous = PlayerPrefs.GetInt(EnemyAICustomization.ENABLED_KEY, 1);
            try
            {
                PlayerPrefs.DeleteKey(EnemyAICustomization.ENABLED_KEY);
                Assert.IsTrue(EnemyAICustomization.Enabled);
                EnemyAICustomization.Enabled = false;
                Assert.IsFalse(EnemyAICustomization.Enabled);
            }
            finally
            {
                if (hadValue) PlayerPrefs.SetInt(EnemyAICustomization.ENABLED_KEY, previous);
                else PlayerPrefs.DeleteKey(EnemyAICustomization.ENABLED_KEY);
                PlayerPrefs.Save();
            }
        }
    }
}
