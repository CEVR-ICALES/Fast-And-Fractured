using FastAndFractured.Customization;
using NUnit.Framework;
using UnityEngine;

namespace FastAndFractured.Tests
{
    public sealed class CustomizationRigTests
    {
        private CustomizationTestKit _kit;
        private CustomizationRig _rig;
        private MeshRenderer _body;
        private Transform _head;
        private Transform _roof;
        private GameObject _hatPrefab;
        private MaterialSkinItem _gold;
        private AttachmentItem _hat;

        [SetUp]
        public void SetUp()
        {
            _kit = new CustomizationTestKit();
            _kit.Skin("Pepe.CharacterSkin.0", _kit.Pepe, _kit.CharacterSkin, true);
            _gold = _kit.Skin("Pepe.CharacterSkin.2", _kit.Pepe, _kit.CharacterSkin, false, _kit.Golden);
            _hatPrefab = _kit.Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
            _hatPrefab.name = "Hat";
            _hat = _kit.Accessory("Pepe.Hat", _kit.Pepe, _hatPrefab, _kit.Head, _kit.VehicleTop);

            var model = _kit.Track(new GameObject("PepeModel"));
            _body = new GameObject("Body").AddComponent<MeshRenderer>();
            _body.transform.SetParent(model.transform);
            _body.sharedMaterials = new[] { _kit.Original, _kit.Original };
            _head = Anchor(model.transform, "head", _kit.Head);
            _roof = Anchor(model.transform, "roof", _kit.VehicleTop);
            _rig = model.AddComponent<CustomizationRig>();
            _rig.Configure(_kit.Pepe, new System.Collections.Generic.List<CustomizationRig.SlotRenderers>
            {
                new CustomizationRig.SlotRenderers { slot = _kit.CharacterSkin, renderers = new System.Collections.Generic.List<Renderer> { _body } }
            });
        }

        [TearDown]
        public void TearDown() => _kit.Dispose();

        [Test]
        public void ASkinSwapsTheMaterialsItKnows()
        {
            _rig.Apply(Preset("CharacterSkin", "Pepe.CharacterSkin.2"), _kit.Catalog);

            CollectionAssert.AreEqual(new[] { _kit.Golden, _kit.Golden }, _body.sharedMaterials);
        }

        [Test]
        public void ApplyingAnotherPresetStartsFromTheOriginalLook()
        {
            _rig.Apply(Preset("CharacterSkin", "Pepe.CharacterSkin.2"), _kit.Catalog);
            _rig.Apply(Preset("CharacterSkin", "Pepe.CharacterSkin.0"), _kit.Catalog);

            CollectionAssert.AreEqual(new[] { _kit.Original, _kit.Original }, _body.sharedMaterials);
        }

        [Test]
        public void AnAccessoryHangsFromItsSlotAnchorWithoutPhysics()
        {
            _rig.Apply(Preset("CharacterHead", "Pepe.Hat"), _kit.Catalog);

            Assert.AreEqual(1, _head.childCount);
            Assert.AreEqual(0, _roof.childCount);
            Assert.IsNull(_head.GetChild(0).GetComponent<Collider>());
        }

        [Test]
        public void OneUnlockCanServeTwoSlots()
        {
            var preset = Preset("CharacterHead", "Pepe.Hat");
            preset.Set("VehicleTop", "Pepe.Hat");

            _rig.Apply(preset, _kit.Catalog);

            Assert.AreEqual(1, _head.childCount);
            Assert.AreEqual(1, _roof.childCount);
        }

        [Test]
        public void ClearingTakesEverythingOff()
        {
            var preset = Preset("CharacterHead", "Pepe.Hat");
            preset.Set("CharacterSkin", "Pepe.CharacterSkin.2");
            _rig.Apply(preset, _kit.Catalog);

            _rig.Clear();

            Assert.AreEqual(0, _head.childCount);
            CollectionAssert.AreEqual(new[] { _kit.Original, _kit.Original }, _body.sharedMaterials);
        }

        [Test]
        public void AnotherCharactersItemIsIgnored()
        {
            _kit.Skin("Carme.CharacterSkin.2", _kit.Carme, _kit.CharacterSkin, false, _kit.Golden);

            _rig.Apply(Preset("CharacterSkin", "Carme.CharacterSkin.2"), _kit.Catalog);

            CollectionAssert.AreEqual(new[] { _kit.Original, _kit.Original }, _body.sharedMaterials);
        }

        private static Transform Anchor(Transform parent, string anchorName, CustomizationSlot slot)
        {
            var anchor = new GameObject(anchorName).AddComponent<CustomizationAnchor>();
            anchor.transform.SetParent(parent);
            anchor.Assign(slot);
            return anchor.transform;
        }

        private static CustomizationPreset Preset(string slot, string item)
        {
            var preset = new CustomizationPreset();
            preset.Set(slot, item);
            return preset;
        }
    }
}
