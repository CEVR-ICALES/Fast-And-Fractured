using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Enums;
using Utilities;
using UnityEditor;
using UnityEngine;
namespace FastAndFractured
{

    public class CharacterCreatorAndSkinsToolsLogic
    {
        //Folder Hierarchy
        private const string RESOURCES_FOLDER_PATH = "Assets/FastAndFractured/Resources";
        private const string LIST_OF_PROTECTED_CHARACTERS = "CharactersSkins/ListOfProtectedCharacters";
        private const string SKIN_PREFIX = "_";
        private const string BASE_SKIN = "0";
        private const int SKIN_STARTING_INT = 1;
        private const string SKIN_CHARACTER_PREFAB_FOLDER = "Character";
        private const string SKIN_CHASSIS_PREFAB_FOLDER = "Chassis";
        private const string SKIN_WHEELS_PREFAB_FOLDER = "Wheels";
        private static string characterFolderPath = RESOURCES_FOLDER_PATH + "/" + LevelConstants.SKINS_LOADER_PATH;
        private const string GAMEPLAY_CAR_NAME = "GameplayCar";
        private const string PATH_TO_CHARACTERS = "Assets/FastAndFractured/Characters";
        private const string PATH_TO_MENU = "Assets/FastAndFractured/!Environment/Scenes/!MainMenuPostRelease/MainMenuAssets";
        private const string PATH_TO_MENU_CHARACTERS = PATH_TO_MENU + "/Prefabs/MenuCarsPrefabs";
        private const string PATH_TO_MENU_CHARACTERS_SCRIPTABLE_OBJECTS = PATH_TO_MENU + "/ScriptableObjects";
        private const string PATH_TO_BASE_CAR_FROM_CHARACTERS = "!Common/BaseCar.prefab";
        private const string SCRIPTABLE_OBJECT_FOlDER = "ScriptableObjects";
        private const string PREFABS_FOLDER = "Prefabs";
        private const string CAR_DATA_SO_NAME = "CarData.asset";
        private const string MENU_DATA_SO_Name = "MenuData.asset";
        private const string UNIQUE_ABILITY_SO_NAME = "UniqueAbilityData.asset";

        private const string LIST_OF_CHARACTERS_DATA_SO_PATH = "CharactersSkins/ListOfCharactersData";
        private const string LIST_OF_MENU_CHARACTERS_DATA_SO_PATH = "CharactersSkins/MainMenuSelectionScreenCharacters";

        //Prefab Hierarchy
        private const string VISUAL_PATH = "Visuals";
        private const string CHARACTER_PATH = "Visuals/Character";
        private const string CHASSIS_PATH = "Visuals/Chassis";
        private const string FRONT_LEFT_WHEEL_PATH = "Visuals/WheelsVisuals/FrontLeftWheel";
        private const string FRONT_RIGHT_WHEEL_PATH = "Visuals/WheelsVisuals/FrontRightWheel";
        private const string BACK_LEFT_WHEEL_PATH = "Visuals/WheelsVisuals/BackLeftWheel";
        private const string BACK_RIGHT_WHEEL_PATH = "Visuals/WheelsVisuals/BackRightWheel";
        private const string TURRET_PATH = "Turret/Visuals/CanonVisuals";
        private const string WHEELS_COLLIDER_PATH = "WheelColliders";
        private const string CHARACTER_HOLDER_NAME = "Character";
        private const string CHARACTER_MODEL_NAME = "CharacterModel";
        private const string CHASIS_MODEL_NAME = "Chassis";
        private const string WHEEL_MODEL_NAME = "WheelVisuals";

        private const int RIGYDBODY_MENU_VARIANT_MASS = 10;


        #region character_creator_related
        public static bool CreateNewCharacter(GameObject characterModel, GameObject chasisModel, GameObject wheelModel, GameObject turretModel, string characterName)
        {
            if (characterModel != null && chasisModel != null && wheelModel != null && turretModel != null && characterName != string.Empty && characterName != null)
            {
                foreach (GameObject model in new GameObject[] { characterModel, chasisModel, wheelModel, turretModel })
                {
                    if (!CheckIfModelHaveVisuals(model))
                    {
                        Debug.LogError("The model " + model.name + " doesn't have a child called 'Visuals'. Use the FBX To Prefab tool to create the character prefab part.");
                        return false;
                    }
                }
                try
                {
                    AssetDatabase.StartAssetEditing();

                    string pathToBaseCar = Path.Combine(PATH_TO_CHARACTERS, PATH_TO_BASE_CAR_FROM_CHARACTERS);
                    string pathToNewCharacterParentFolder = Path.Combine(PATH_TO_CHARACTERS, characterName);
                    if (!File.Exists(pathToBaseCar))
                    {
                        Debug.LogError("File base car doesn't exit in " + pathToBaseCar);
                        return false;
                    }

                    FileUtils.CheckAndCreateDirectory(pathToNewCharacterParentFolder);

                    string prefabsDirectory = Path.Combine(pathToNewCharacterParentFolder, PREFABS_FOLDER);

                    FileUtils.CheckAndCreateDirectory(prefabsDirectory);

                    GameObject baseCar = AssetDatabase.LoadAssetAtPath(pathToBaseCar, typeof(GameObject)) as GameObject;
                    GameObject newBaseCar = PrefabUtility.InstantiatePrefab(baseCar) as GameObject;
                    GameObject newBaseCarFromSource;
                    newBaseCar.name = characterName + GAMEPLAY_CAR_NAME;
                    Transform characterHolder = newBaseCar.transform.Find(CHARACTER_PATH);
                    Transform chassisHolder = newBaseCar.transform.Find(CHASSIS_PATH);
                    Transform frontLeftWheelHolder = newBaseCar.transform.Find(FRONT_LEFT_WHEEL_PATH);
                    Transform frontRightWheelHolder = newBaseCar.transform.Find(FRONT_RIGHT_WHEEL_PATH);
                    Transform backLeftWheelHolder = newBaseCar.transform.Find(BACK_LEFT_WHEEL_PATH);
                    Transform backRightWheelHolder = newBaseCar.transform.Find(BACK_RIGHT_WHEEL_PATH);
                    Transform turretHolder = newBaseCar.transform.Find(TURRET_PATH);
                    GameObject[] wheelsMesh = new GameObject[4];
                    string pathToCreateNewCharacter = Path.Combine(prefabsDirectory, newBaseCar.name + ".prefab");
                    try
                    {
                        characterModel = PrefabUtility.InstantiatePrefab(characterModel, characterHolder) as GameObject;
                        characterModel.name = characterName + CHARACTER_HOLDER_NAME;
                        Transform model = characterModel.transform.Find(VISUAL_PATH).GetChild(0);
                        model.name = CHARACTER_MODEL_NAME;
                        chasisModel = PrefabUtility.InstantiatePrefab(chasisModel, chassisHolder) as GameObject;
                        chasisModel.name = characterName + CHASIS_MODEL_NAME;
                        wheelsMesh[0] = PrefabUtility.InstantiatePrefab(wheelModel, frontRightWheelHolder) as GameObject;
                        wheelsMesh[1] = PrefabUtility.InstantiatePrefab(wheelModel, backLeftWheelHolder) as GameObject;
                        wheelsMesh[2] = PrefabUtility.InstantiatePrefab(wheelModel, backRightWheelHolder) as GameObject;
                        wheelsMesh[3] = PrefabUtility.InstantiatePrefab(wheelModel, frontLeftWheelHolder) as GameObject;
                        turretModel = PrefabUtility.InstantiatePrefab(turretModel, turretHolder) as GameObject;
                        foreach (var wheelMesh in wheelsMesh)
                        {
                            wheelMesh.name = WHEEL_MODEL_NAME;
                        }
                        PrefabUtility.SaveAsPrefabAsset(newBaseCar, pathToCreateNewCharacter);
                        UnityEngine.Object.DestroyImmediate(newBaseCar);
                        AssetDatabase.StopAssetEditing();
                        AssetDatabase.SaveAssets();
                        AssetDatabase.Refresh();
                        AssetDatabase.StartAssetEditing();
                        newBaseCarFromSource = AssetDatabase.LoadAssetAtPath(pathToCreateNewCharacter, typeof(GameObject)) as GameObject;
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        return false;
                    }

                    string scriptableObjectDirectory = Path.Combine(pathToNewCharacterParentFolder, SCRIPTABLE_OBJECT_FOlDER);

                    FileUtils.CheckAndCreateDirectory(scriptableObjectDirectory);
                    CharacterData characterData = ScriptableObject.CreateInstance<CharacterData>();
                    if (!File.Exists(scriptableObjectDirectory))
                    {
                        characterData.name = characterName + CAR_DATA_SO_NAME;
                        characterData.CharacterName = characterName;
                        characterData.CarDefaultPrefab = newBaseCarFromSource;
                        string carDataSOPath = Path.Combine(scriptableObjectDirectory, characterData.name);
                        AssetDatabase.CreateAsset(characterData, carDataSOPath);
                        AddCharacterToListOfCharactersData(characterData);
                        Debug.Log("File " + carDataSOPath + " created");
                    }


                    if (!File.Exists(scriptableObjectDirectory))
                    {
                        AbilityData abilityData = ScriptableObject.CreateInstance<AbilityData>();
                        abilityData.name = characterName + UNIQUE_ABILITY_SO_NAME;
                        string uniqueAbilitySOPath = Path.Combine(scriptableObjectDirectory, abilityData.name);
                        AssetDatabase.CreateAsset(abilityData, uniqueAbilitySOPath);
                        Debug.Log("File " + abilityData + " created");
                    }

                    if (!CreateMenuVariant(newBaseCarFromSource, characterName, wheelsMesh, characterData))
                    {
                        Debug.LogError("Menu Variant of the character was not created");
                    }
                    AssetDatabase.StopAssetEditing();
                }
                catch (Exception e)
                {
                    AssetDatabase.StopAssetEditing();
                    Debug.LogException(e);
                    return false;
                }
                return true;
            }
            Debug.LogError("No empty labelfields");
            return false;
        }

        private static bool CheckIfModelHaveVisuals(GameObject model)
        {
            Transform modelVisual = model.transform.Find(VISUAL_PATH);
            return modelVisual != null;
        }

        private static bool CreateMenuVariant(GameObject gameplayCarParent, string characterName, GameObject[] wheelsMesh, CharacterData characterData)
        {
            if (!FileUtils.DirectoryExist(PATH_TO_MENU_CHARACTERS))
            {
                return false;
            }
            try
            {
                GameObject menuVariant = PrefabUtility.InstantiatePrefab(gameplayCarParent) as GameObject;
                menuVariant.name = characterName + SKIN_PREFIX + BASE_SKIN;
                MonoBehaviour[] monoBehavioursScripts = menuVariant.GetComponents<MonoBehaviour>();
                foreach (MonoBehaviour monoBehaviour in monoBehavioursScripts)
                {
                    UnityEngine.Object.DestroyImmediate(monoBehaviour);
                }
                Transform wheelsColliderParent = menuVariant.transform.Find(WHEELS_COLLIDER_PATH);
                MonoBehaviour[] monoBehavioursInWheelsCollider = menuVariant.GetComponentsInChildren<MonoBehaviour>();
                Collider[] collidersInWheelsCollider = wheelsColliderParent.GetComponentsInChildren<Collider>();
                foreach (MonoBehaviour monoBehaviour1 in monoBehavioursInWheelsCollider)
                {
                    UnityEngine.Object.DestroyImmediate(monoBehaviour1);
                }
                foreach (Collider collider in collidersInWheelsCollider)
                {
                    collider.gameObject.AddComponent<SphereCollider>().radius = 1f;
                    UnityEngine.Object.DestroyImmediate(collider);
                }

                menuVariant.AddComponent<CharSelectionSimulatedMovement>();
                string pathToCreateMenuCharacter = Path.Combine(PATH_TO_MENU_CHARACTERS, menuVariant.name + ".prefab");
                PrefabUtility.SaveAsPrefabAsset(menuVariant, pathToCreateMenuCharacter);
                UnityEngine.Object.DestroyImmediate(menuVariant);
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                AssetDatabase.StartAssetEditing();
                GameObject assetMenuVariant = AssetDatabase.LoadAssetAtPath(pathToCreateMenuCharacter, typeof(GameObject)) as GameObject;
                Rigidbody rigidbody = assetMenuVariant.GetComponent<Rigidbody>();
                rigidbody.mass = RIGYDBODY_MENU_VARIANT_MASS;
                CharSelectionSimulatedMovement charSelectionSimulatedMovement = assetMenuVariant.GetComponent<CharSelectionSimulatedMovement>();
                charSelectionSimulatedMovement.WheelsMesh = wheelsMesh;
                string carDataSOPath = FileUtils.NormalizePath(Path.Combine(PATH_TO_MENU_CHARACTERS_SCRIPTABLE_OBJECTS, characterName + MENU_DATA_SO_Name));

                if (!File.Exists(carDataSOPath))
                {
                    CharacterMenuData characterMenuData = ScriptableObject.CreateInstance<CharacterMenuData>();
                    characterMenuData.name = characterName + CAR_DATA_SO_NAME;
                    characterMenuData.CharacterName = characterName;
                    characterMenuData.CharacterDescription = "Menu." + characterName;
                    characterMenuData.Models = new GameObject[] { assetMenuVariant };
                    characterMenuData.CharacterStats = characterData;
                    AssetDatabase.CreateAsset(characterMenuData, carDataSOPath);
                    AddCharacterToListOfMenuCharactersData(characterMenuData);
                    Debug.Log("File " + carDataSOPath + " created");
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return false;
            }
            return true;
        }

        public static void DeleteACharacter(string characterName)
        {
            ListOfProtectedCharacters listOfProtectedCharacters = Resources.Load<ListOfProtectedCharacters>(LIST_OF_PROTECTED_CHARACTERS);
            if (listOfProtectedCharacters == null)
            {
                Debug.LogError("List of protected characters doesn't exist. To prevent any important character delete, the function will not procced. Check on the Resources file '" + listOfProtectedCharacters + "'");
                return;
            }
            if (listOfProtectedCharacters.ProtectedCharacters.Contains(characterName))
            {
                Debug.LogError("The character " + characterName + " is protected on the " + LIST_OF_PROTECTED_CHARACTERS + " from the Resources Folder. The function will not procced.");
                return;
            }
            RemoveCharacterFromListOfCharactersData(characterName);
            RemoveCharacterFromListOfMenuCharactersData(characterName);
            string carDataSOPath = Path.Combine(PATH_TO_MENU_CHARACTERS_SCRIPTABLE_OBJECTS, characterName + MENU_DATA_SO_Name);
            string characterMenuVariantPath = Path.Combine(PATH_TO_MENU_CHARACTERS, characterName + SKIN_PREFIX);

            FileUtils.DeleteAsset(carDataSOPath);
            int skinNum = ReturnSkinCountOfACharacter(characterName);
            for (int i = skinNum; i >= 0; i--)
            {
                string characterMenuVariantSkinPath = characterMenuVariantPath + i + ".prefab";
                FileUtils.DeleteAsset(characterMenuVariantSkinPath);
            }
            string pathToDeleteCharacterParentFolder = Path.Combine(PATH_TO_CHARACTERS, characterName);
            string pathToDeleteCharacterSkinParentFolder = Path.Combine(characterFolderPath, characterName);
            string[] pathsToDeleteCharacterFromGame = new string[] { pathToDeleteCharacterParentFolder, pathToDeleteCharacterSkinParentFolder};
          foreach(string pathToDeleteCharacterFromGame in pathsToDeleteCharacterFromGame)
          {
                if (!FileUtils.DeleteFolder(pathToDeleteCharacterFromGame))
                {
                    Debug.LogError("Folder " + pathToDeleteCharacterFromGame + "wasn't able to be deleted. Check if the folder already exist.");
                    return;
                }
          }
            Debug.Log("Character " + characterName + " deleted Succesfully");
        }

        private static void AddCharacterToListOfCharactersData(CharacterData characterData)
        {
            ListOfCharactersData listOfCharactersData = Resources.Load<ListOfCharactersData>(LIST_OF_CHARACTERS_DATA_SO_PATH);
            if(listOfCharactersData == null)
            {
                Debug.LogWarning("List of characters data doesn't exist. If this file doesn't exist, there will be no data available for the characters. Create it in the Resources/CharactersSkins folder.");
                return;
            }
            listOfCharactersData.listOfCharactersData.Add(characterData);
            EditorUtility.SetDirty(listOfCharactersData);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void RemoveCharacterFromListOfCharactersData(string characterName)
        {
            ListOfCharactersData listOfCharactersData = Resources.Load<ListOfCharactersData>(LIST_OF_CHARACTERS_DATA_SO_PATH);
            if (listOfCharactersData == null)
            {
                Debug.LogWarning("List of characters data doesn't exist. If this file doesn't exist, there will be no data available for the characters. Create it in the Resources/CharactersSkins folder.");
                return;
            }
            CharacterData characterDataToRemove = listOfCharactersData.listOfCharactersData.Find(characterData => characterData.CharacterName == characterName);
            if(characterDataToRemove != null)
            {
                listOfCharactersData.listOfCharactersData.Remove(characterDataToRemove);
                EditorUtility.SetDirty(listOfCharactersData);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }

        private static void AddCharacterToListOfMenuCharactersData(CharacterMenuData characterMenuData)
        {
            MainMenuSelectionScreenCharacters listOfMenuCharactersData = Resources.Load<MainMenuSelectionScreenCharacters>(LIST_OF_MENU_CHARACTERS_DATA_SO_PATH);
            if (listOfMenuCharactersData == null)
            {
                Debug.LogWarning("List of menu characters data doesn't exist. If this file doesn't exist, there will be no data available for the character selection screen. Create it in the Resources/CharactersSkins folder.");
                return;
            }
            listOfMenuCharactersData.allMainMenuCharactersData.Add(characterMenuData);
            EditorUtility.SetDirty(listOfMenuCharactersData);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void RemoveCharacterFromListOfMenuCharactersData(string characterName)
        {
            MainMenuSelectionScreenCharacters listOfMenuCharactersData = Resources.Load<MainMenuSelectionScreenCharacters>(LIST_OF_MENU_CHARACTERS_DATA_SO_PATH);
            if (listOfMenuCharactersData == null)
            {
                Debug.LogWarning("List of menu characters data doesn't exist. If this file doesn't exist, there will be no data available for the character selection screen. Create it in the Resources/CharactersSkins folder.");
                return;
            }
            CharacterMenuData characterMenuDataToRemove = listOfMenuCharactersData.allMainMenuCharactersData.Find(characterMenuData => characterMenuData.CharacterDescription == "Menu." + characterName);
            if (characterMenuDataToRemove != null)
            {
                listOfMenuCharactersData.allMainMenuCharactersData.Remove(characterMenuDataToRemove);
                EditorUtility.SetDirty(listOfMenuCharactersData);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
        #endregion

        #region skin_folders
        public static void CreateNewCharacterInCharacterSkinsFolder(string CharacterName)
        {
            if (!Directory.Exists(characterFolderPath))
            {
                Debug.LogError("Folder " + characterFolderPath + " doesn't exist");
                return;
            }
            AssetDatabase.CreateFolder(characterFolderPath, CharacterName);
        }

        public static string[] ReturnCharactersInCharacterSkinsFolder()
        {
            if (!Directory.Exists(characterFolderPath))
            {
                Debug.LogError("Folder " + characterFolderPath + " doesn't exist");
                return null;
            }
            string[] charactersFolder = Directory.GetDirectories(characterFolderPath, "*", SearchOption.TopDirectoryOnly);
            string[] currentCharacters = new string[charactersFolder.Length];
            for (int i = 0; i < charactersFolder.Length; i++)
            {
                currentCharacters[i] = Path.GetFileName(charactersFolder[i]);
            }
            return currentCharacters;
        }

        public static int ReturnSkinCountOfACharacter(string name)
        {
            string characterDirectory = Path.Combine(characterFolderPath, name);
            if (!FileUtils.DirectoryExist(characterDirectory))
                return -1;
            string[] characterSkins = Directory.GetDirectories(characterDirectory, "*", SearchOption.TopDirectoryOnly);
            return characterSkins.Length;
        }

        #endregion
    }

}
