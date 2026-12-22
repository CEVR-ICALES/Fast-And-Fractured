using System.Collections.Generic;
using FastAndFractured.Customization;
using Unity.Cinemachine;
using UnityEngine; 
namespace FastAndFractured
{
    public class CharacterDataProvider
    {
        private readonly List<CharacterData> _charactersData;

        public CharacterDataProvider(List<CharacterData> charactersData)
        {
            _charactersData = charactersData ?? new List<CharacterData>();
        }

        public GameObject GetCharacterPrefab(string nameCode)
        {
            LevelUtilities.ParseCharacterNameCode(nameCode, out string name, out int skinNum);

            foreach (var character in _charactersData)
            {
                if (character.CharacterName == name)
                {
                        return character.CarDefaultPrefab;
                }
            }
            Debug.LogWarning($"Character with name {name} (from code {nameCode}) not found in CharacterData.");
            return null;
        }

        public void ApplyCustomization(string nameCode, GameObject instantiatedCar, bool isEnemyAI)
        {
            if (isEnemyAI) PlayerCustomization.ApplyTo(instantiatedCar, EnemyAICustomization.For(CharacterCode.CharacterOf(nameCode)));
            else PlayerCustomization.ApplyTo(instantiatedCar, nameCode);
        }

        public List<string> CreateAllPossibleCharacterNameCodes(Dictionary<string, int> characterSelectedLimitTracker)
        {
            var allNameCodes = new List<string>();
            characterSelectedLimitTracker.Clear();
            int presets = PlayerCustomization.Catalog.PresetsPerCharacter;
            int codesPerCharacter = Mathf.Max(presets, LevelConstants.DEFAULT_LIMIT_OF_SAME_CHARACTER_SPAWNED);
            foreach (var character in _charactersData)
            {
                characterSelectedLimitTracker.Add(character.CharacterName, 0);
                for (int i = 0; i < codesPerCharacter; i++)
                    allNameCodes.Add(CharacterCode.Of(character.CharacterName, i % presets));
            }
            return allNameCodes;
        }

        public void SetShakeLocalProfile(GameObject baseCar, int playerCount)
        {
            GameObject playerBase = baseCar.transform.parent.gameObject;
            // Include inactive: the multiplayer player root keeps its camera rig inactive until the
            // owner is known, and a missing camera must not abort the whole spawn.
            CameraBehaviours camera = playerBase.GetComponentInChildren<CameraBehaviours>(true);
            if (camera != null)
                camera.SetLocalCinemachineImpulseListener(playerCount);
        }
    }
}
