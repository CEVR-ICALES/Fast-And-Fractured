using System.Collections.Generic;
using FastAndFractured.Customization;
using UnityEditor;
using UnityEngine;

namespace FastAndFractured.Tests
{
    public sealed class CustomizationTestKit
    {
        public sealed class MemoryStore : ICustomizationStore
        {
            public CustomizationProfile Saved = new CustomizationProfile();
            public int Saves;

            public CustomizationProfile Load() => JsonUtility.FromJson<CustomizationProfile>(JsonUtility.ToJson(Saved));

            public void Save(CustomizationProfile profile)
            {
                Saved = JsonUtility.FromJson<CustomizationProfile>(JsonUtility.ToJson(profile));
                Saves++;
            }
        }

        public const string PEPE = "Pepe";
        public const string CARME = "Carme";

        public readonly CustomizationCatalog Catalog;
        public readonly CustomizationSlot CharacterSkin;
        public readonly CustomizationSlot Head;
        public readonly CustomizationSlot VehicleTop;
        public readonly CharacterData Pepe;
        public readonly CharacterData Carme;
        public readonly Material Original;
        public readonly Material Golden;

        private readonly List<Object> _created = new List<Object>();

        public CustomizationTestKit()
        {
            CharacterSkin = Slot("CharacterSkin", CustomizationCategory.CHARACTER, true);
            Head = Slot("CharacterHead", CustomizationCategory.CHARACTER, false);
            VehicleTop = Slot("VehicleTop", CustomizationCategory.VEHICLE, false);
            Pepe = Character(PEPE);
            Carme = Character(CARME);
            Original = Track(new Material(Shader.Find("Hidden/InternalErrorShader")) { name = "Original" });
            Golden = Track(new Material(Shader.Find("Hidden/InternalErrorShader")) { name = "Golden" });
            Catalog = Track(ScriptableObject.CreateInstance<CustomizationCatalog>());
            Set(Catalog, so => so.FindProperty("presetsPerCharacter").intValue = 3);
            AddSlots(CharacterSkin, Head, VehicleTop);
        }

        public CustomizationSlot Slot(string id, CustomizationCategory category, bool required)
        {
            var slot = Track(ScriptableObject.CreateInstance<CustomizationSlot>());
            slot.name = id;
            Set(slot, so =>
            {
                so.FindProperty("id").stringValue = id;
                so.FindProperty("category").enumValueIndex = (int)category;
                so.FindProperty("required").boolValue = required;
            });
            return slot;
        }

        public CharacterData Character(string characterName)
        {
            var character = Track(ScriptableObject.CreateInstance<CharacterData>());
            character.CharacterName = characterName;
            return character;
        }

        public MaterialSkinItem Skin(string id, CharacterData character, CustomizationSlot slot, bool byDefault, Material replacement = null)
        {
            var item = Track(ScriptableObject.CreateInstance<MaterialSkinItem>());
            item.name = id;
            Set(item, so =>
            {
                Unlockable(so, id, byDefault, character);
                so.FindProperty("slot").objectReferenceValue = slot;
                if (replacement == null) return;
                SerializedProperty swaps = so.FindProperty("swaps");
                swaps.arraySize = 1;
                swaps.GetArrayElementAtIndex(0).FindPropertyRelative("original").objectReferenceValue = Original;
                swaps.GetArrayElementAtIndex(0).FindPropertyRelative("replacement").objectReferenceValue = replacement;
            });
            AddItems(item);
            return item;
        }

        public AttachmentItem Accessory(string id, CharacterData character, GameObject prefab, params CustomizationSlot[] slots)
        {
            var item = Track(ScriptableObject.CreateInstance<AttachmentItem>());
            item.name = id;
            Set(item, so =>
            {
                Unlockable(so, id, false, character);
                SerializedProperty placements = so.FindProperty("placements");
                placements.arraySize = slots.Length;
                for (int i = 0; i < slots.Length; i++)
                {
                    SerializedProperty placement = placements.GetArrayElementAtIndex(i);
                    placement.FindPropertyRelative("slot").objectReferenceValue = slots[i];
                    placement.FindPropertyRelative("prefab").objectReferenceValue = prefab;
                    placement.FindPropertyRelative("scale").vector3Value = Vector3.one;
                }
            });
            AddItems(item);
            return item;
        }

        public RewardTable Rewards(params (int level, UnlockableItem item)[] rewards)
        {
            var table = Track(ScriptableObject.CreateInstance<RewardTable>());
            Set(table, so =>
            {
                SerializedProperty list = so.FindProperty("rewards");
                list.arraySize = rewards.Length;
                for (int i = 0; i < rewards.Length; i++)
                {
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("level").intValue = rewards[i].level;
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("item").objectReferenceValue = rewards[i].item;
                }
            });
            return table;
        }

        public T Track<T>(T created) where T : Object
        {
            _created.Add(created);
            return created;
        }

        public void Dispose()
        {
            foreach (Object created in _created)
                if (created != null) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private void AddSlots(params CustomizationSlot[] slots) => Set(Catalog, so => Append(so.FindProperty("slots"), slots));

        private void AddItems(params UnlockableItem[] items) => Set(Catalog, so => Append(so.FindProperty("items"), items));

        private static void Append(SerializedProperty list, Object[] values)
        {
            foreach (Object value in values)
            {
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = value;
            }
        }

        private static void Unlockable(SerializedObject so, string id, bool byDefault, CharacterData character)
        {
            so.FindProperty("id").stringValue = id;
            so.FindProperty("unlockedByDefault").boolValue = byDefault;
            so.FindProperty("character").objectReferenceValue = character;
        }

        private static void Set(Object target, System.Action<SerializedObject> edit)
        {
            var so = new SerializedObject(target);
            edit(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
