using Assets.SimpleLocalization.Scripts;
using Enums;
using FastAndFractured;
using FastAndFractured.Customization;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utilities;

public class CharacterSelectorManager : AbstractSingleton<CharacterSelectorManager>
{

    public MainMenuSelectionScreenCharacters mainMenuSelectionScreenCharacters;
    public CharacterMenuData[] AllCharacters {get=>mainMenuSelectionScreenCharacters.allMainMenuCharactersData.ToArray();}

    /// <summary>Fired whenever the local character/preset display changes. Emits the canonical code, e.g. "Pepe_0".</summary>
    public event Action<string> OnCharacterCodeChanged;

    /// <summary>Canonical code of the currently displayed character, e.g. "MariaAntonia_2".</summary>
    public string CurrentCharacterCode =>
        AllCharacters != null && AllCharacters.Length > 0
            ? CharacterCode.Of(AllCharacters[_currentCharacterIndex].CharacterName, _currentPresetIndex)
            : string.Empty;

    private static int PresetCount => Mathf.Max(1, PlayerCustomization.Catalog.PresetsPerCharacter);

    // all information we want to show...
    [Header("Canvas")]
    public Image charIcon;
    public TextMeshProUGUI charName;
    public TextMeshProUGUI charDescription;
    public TextMeshProUGUI charCarWeight;
    public TextMeshProUGUI charCarMaxSpeed;
    public TextMeshProUGUI charCarMaxEndurance;
    public TextMeshProUGUI charCarBaseForce;
    public TextMeshProUGUI charCarAcceleration;
    public TextMeshProUGUI charCarManuver;
    public Image charCarWeightImage;
    public Image charCarMaxSpeedImage;
    public Image charCarMaxEnduranceImage;
    public Image charCarBaseForceImage;
    public Image charCarAccelerationImage;
    public Image charCarManuverImage;

    [FormerlySerializedAs("skinUnlockedValueText")] public TextMeshProUGUI presetIndexText;
    [SerializeField] private Image customizationPortrait;

    private const int MENU_MODEL_INDEX = 0;
    private const string SELECTED_PLAYER_KEY = LegacySkins.SELECTED_PLAYER_KEY;

    [Header("Car Anims Related")]
    [SerializeField] private Transform modelSpawnPosition;
    [SerializeField] private Button selectAndStartButton;
    [SerializeField] private Collider carStopCollider;
    [SerializeField] private float modelChangeTimerDuration;
    private ITimer _modelChangeTimer;


    private GameObject _currentModelInstance;
    private int _currentCharacterIndex;
    private int _currentPresetIndex;

    protected override void Initialize()
    {
        _currentCharacterIndex = 0;
        _currentPresetIndex = 0;
        string selected = PlayerPrefs.GetString(SELECTED_PLAYER_KEY, string.Empty);
        string selectedCharacter = CharacterCode.CharacterOf(selected);
        for (int i = 0; i < AllCharacters.Length; i++)
        {
            if (AllCharacters[i].CharacterName != selectedCharacter) continue;
            _currentCharacterIndex = i;
            _currentPresetIndex = Mathf.Clamp(CharacterCode.PresetOf(selected), 0, PresetCount - 1);
            break;
        }
        PlayerCustomization.Changed += RefreshPreset;
        UpdateCharacterDisplay();
    }

    private void OnDestroy() => PlayerCustomization.Changed -= RefreshPreset;

    public void SelectNextCharacter()
    {
        if (_modelChangeTimer != null) return;
        int newIndex = _currentCharacterIndex + 1;
        if (newIndex >= AllCharacters.Length) newIndex = 0;
        ChangeCharacter(newIndex);
    }

    public void SelectPreviousCharacter()
    {
        if (_modelChangeTimer != null) return;
        int newIndex = _currentCharacterIndex - 1;
        if (newIndex < 0) newIndex = AllCharacters.Length - 1;
        ChangeCharacter(newIndex);
    }

    public void SelectNextSkin() => ChangePreset(1);

    public void SelectPreviousSkin() => ChangePreset(-1);

    public void OpenCustomization() =>
        CustomizationScreen.Open(ScreensType.CHARACTER_SELECTION, CustomizationScreen.SCREEN_TRANSITION_SECONDS, AllCharacters[_currentCharacterIndex].CharacterName, _currentPresetIndex);

    private void ChangePreset(int step)
    {
        if (_modelChangeTimer != null) return;
        _currentPresetIndex = (_currentPresetIndex + step + PresetCount) % PresetCount;
        ChangeCurrentDisplayedModel(AllCharacters[_currentCharacterIndex]);
        ChangePlayerIcon();
    }

    private void RefreshPreset()
    {
        if (_currentModelInstance == null) return;
        _currentPresetIndex = PlayerCustomization.Presets.SelectedIndex(AllCharacters[_currentCharacterIndex].CharacterName);
        ShowPresetIndex();
        PlayerCustomization.ApplyTo(_currentModelInstance, CurrentCharacterCode);
        ChangePlayerIcon();
        OnCharacterCodeChanged?.Invoke(CurrentCharacterCode);
    }

    private void ChangeCharacter(int newIndex)
    {
        _currentCharacterIndex = newIndex;
        _currentPresetIndex = PlayerCustomization.Presets.SelectedIndex(AllCharacters[newIndex].CharacterName);
        UpdateCharacterDisplay();
        OnCharacterCodeChanged?.Invoke(CurrentCharacterCode);
    }

    private void UpdateCharacterDisplay()
    {
        CharacterMenuData character = AllCharacters[_currentCharacterIndex];

        ChangeCurrentDisplayedModel(character);

        ChangePlayerIcon();

        UpdateInformationTexts(character);
    }

    private void UpdateInformationTexts(CharacterMenuData character) // PROVISIONAL
    {
        charName.text = character.CharacterName;
        charDescription.GetComponent<LocalizedText>().LocalizationKey = character.CharacterDescription;
        charDescription.GetComponent<LocalizedText>().Localize();

        charCarWeight.text = Math.Round(Mathf.Clamp01(character.CharacterStats.Weight / 2000f) * 100f).ToString() + "%";
        charCarMaxSpeed.text = Math.Round(Mathf.Clamp01(character.CharacterStats.MaxSpeed / 250f) * 100f).ToString() + "%";
        charCarMaxEndurance.text = Math.Round(Mathf.Clamp01(character.CharacterStats.MaxEndurance / 1500f) * 100f).ToString() + "%";
        charCarBaseForce.text = Math.Round(Mathf.Clamp01(character.CharacterStats.BaseForce / 600000f) * 100f).ToString() + "%";
        charCarManuver.text = Math.Round(Mathf.Clamp01(character.CharacterStats.HandlingSmoothnes / 10f) * 100f).ToString() + "%";

        charCarWeightImage.fillAmount = Mathf.Clamp01(character.CharacterStats.Weight / 2000f);
        charCarMaxSpeedImage.fillAmount = Mathf.Clamp01(character.CharacterStats.MaxSpeed / 250f);
        charCarMaxEnduranceImage.fillAmount = Mathf.Clamp01(character.CharacterStats.MaxEndurance / 1500f);
        charCarBaseForceImage.fillAmount = Mathf.Clamp01(character.CharacterStats.BaseForce / 600000f);
        charCarManuverImage.fillAmount = Mathf.Clamp01(character.CharacterStats.HandlingSmoothnes / 10f);
        
        if(character.CharacterName == "Pepe"){
            charCarAcceleration.text = Math.Round((1f - Mathf.Clamp01(character.CharacterStats.Acceleration / 12000f)) * 100f).ToString() + "%";
            charCarAccelerationImage.fillAmount = 1f - Mathf.Clamp01(character.CharacterStats.Acceleration / 12000f);
        }
        else {
            charCarAcceleration.text = Math.Round(Mathf.Clamp01(character.CharacterStats.Acceleration / 8000f) * 100f).ToString() + "%";
            charCarAccelerationImage.fillAmount = Mathf.Clamp01(character.CharacterStats.Acceleration / 8000f);
        }
    }

    private void ChangePlayerIcon()
    {
        Sprite icon = ResourcesManager.Instance.GetResourcesSprite(CustomizationSprites.KeyFor(CurrentCharacterCode));

        if(icon != null)
        {
            charIcon.sprite = icon;
            if (customizationPortrait != null) customizationPortrait.sprite = icon;
        }
    }

    private void ChangeCurrentDisplayedModel(CharacterMenuData character)
    {
        if (_currentModelInstance != null)
        {
            GameObject lastModelInstance = _currentModelInstance.gameObject;
            carStopCollider.enabled = false;
            _currentModelInstance.GetComponent<CharSelectionSimulatedMovement>().MoveCarForward();
            _modelChangeTimer = TimerSystem.Instance.CreateTimer(modelChangeTimerDuration, onTimerDecreaseComplete: () =>
            {
                Destroy(lastModelInstance);
                carStopCollider.enabled = true;
                _modelChangeTimer = null;
            });
        }
        _currentModelInstance = Instantiate(character.Models[MENU_MODEL_INDEX], modelSpawnPosition.position, Quaternion.identity);
        _currentModelInstance.name = character.Models[MENU_MODEL_INDEX].name;
        PlayerCustomization.ApplyTo(_currentModelInstance, CurrentCharacterCode);
        _currentModelInstance.GetComponent<CharSelectionSimulatedMovement>().MoveCarForward();
        ShowPresetIndex();
        selectAndStartButton.interactable = true;
        OnCharacterCodeChanged?.Invoke(CurrentCharacterCode);
    }

    public void SaveCurrentSelected()
    {
        CharacterMenuData character = AllCharacters[_currentCharacterIndex];
        PlayerCustomization.Presets.Select(character.CharacterName, _currentPresetIndex);
        PlayerPrefs.SetString(SELECTED_PLAYER_KEY, CurrentCharacterCode);
    }

    public void FullUnlockSkins() => PlayerCustomization.UnlockEverything();

    private void ShowPresetIndex()
    {
        if (presetIndexText != null) presetIndexText.text = $"{_currentPresetIndex + 1} / {PresetCount}";
    }
}
