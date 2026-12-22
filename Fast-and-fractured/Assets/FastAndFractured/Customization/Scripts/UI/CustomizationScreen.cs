using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SimpleLocalization.Scripts;
using Enums;
using FastAndFractured.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FastAndFractured.Customization
{
    [RequireComponent(typeof(MenuScreen))]
    public sealed class CustomizationScreen : MonoBehaviour
    {
        [Serializable]
        public struct CategoryCard
        {
            public CustomizationCategory category;
            public Sprite image;
        }

        public const float SCREEN_TRANSITION_SECONDS = 0.25f;

        #region Constants

        private const string ROSTER_RESOURCE = "CharactersSkins/MainMenuSelectionScreenCharacters";
        private const string TITLE_KEY = "Customization.Title";
        private const string PRESET_KEY = "Customization.Preset";
        private const string CATEGORY_KEY_PREFIX = "Customization.Category.";
        private const string COMING_SOON_KEY = "Customization.ComingSoon";
        private const string NONE_KEY = "Customization.None";
        private const string EQUIPPED_KEY = "Customization.Equipped";
        private const string UNLOCKED_KEY = "Customization.Unlocked";
        private const string UNLOCKS_AT_KEY = "Customization.UnlocksAtLevel";
        private const string LOCKED_KEY = "Customization.Locked";
        private const string LEVEL_TAG_KEY = "Customization.LevelTag";
        private const string VIEW_HINT_KEY = "Customization.ViewHint";
        private const string BACK_LABEL = "<";
        private const int MENU_MODEL_INDEX = 0;
        private const int NO_PRESET = -1;
        private const int ITEM_COLUMNS = 2;
        private const float MARGIN = 60f;
        private const float HALF_MARGIN = MARGIN * 0.5f;
        private const float QUARTER_MARGIN = MARGIN * 0.25f;
        private const float BACK_SIZE = 150f;
        private const float HEADER_BOARD_WIDTH = 1100f;
        private const float TITLE_WIDTH = 1000f;
        private const float TITLE_HEIGHT_RATIO = 0.6f;
        private const float SUBTITLE_HEIGHT_RATIO = 0.4f;
        private const float TITLE_FONT_SIZE = 64f;
        private const float SUBTITLE_FONT_SIZE = 40f;
        private const float HEADER_HEIGHT = 190f;
        private const float CARD_WIDTH = 380f;
        private const float CARD_HEIGHT = 520f;
        private const float CARD_SPACING = 70f;
        private const float CARD_FONT_SIZE = 52f;
        private const float CARD_NOTE_FONT_SIZE = 30f;
        private const float CARD_FOCUS_SCALE = 1.12f;
        private const float CARD_IMAGE_SIDE_INSET = 30f;
        private const float CARD_IMAGE_TOP_INSET = 120f;
        private const float CARD_IMAGE_BOTTOM_INSET = 60f;
        private const float CARD_NOTE_INSET = 10f;
        private const float CARD_NOTE_BOTTOM_INSET = 30f;
        private const float BOARD_EXTRA_WIDTH = 40f;
        private const int BOARD_PADDING = 20;
        private const float COLUMN_SPACING = 14f;
        private const float CHARACTER_COLUMN_WIDTH = 330f;
        private const float CHARACTER_BUTTON_HEIGHT = 110f;
        private const float CHARACTER_FONT_SIZE = 34f;
        private const float CHARACTER_MIN_FONT_SIZE = 20f;
        private const float PORTRAIT_INSET = 8f;
        private const float CHARACTER_LABEL_PADDING = 10f;
        private const float PRESET_LABEL_HEIGHT = 56f;
        private const float PRESET_BUTTON_SIZE = 90f;
        private const float LABEL_FONT_SIZE = 30f;
        private const float COLUMN_GAP = 40f;
        private const float ITEMS_COLUMN_WIDTH = 380f;
        private const float SCROLL_INSET = 10f;
        private const float ITEMS_SPACING = 10f;
        private const float SLOT_HEADER_HEIGHT = 46f;
        private const float TILE_SIZE = 168f;
        private const float TILE_SPACING = 12f;
        private const float TILE_FONT_SIZE = 20f;
        private const float TILE_ICON_INSET = 14f;
        private const float TILE_LABEL_HEIGHT = 44f;
        private const float TILE_LABEL_PADDING = 6f;
        private const float INFO_HEIGHT = 70f;
        private const float INFO_WIDTH = 900f;
        private const float INFO_FONT_SIZE = 34f;
        private const float INFO_GAP = 20f;
        private const float INFO_PADDING = 20f;
        private const float HINT_WIDTH = 760f;
        private const float HINT_HEIGHT = 50f;
        private const float HINT_FONT_SIZE = 26f;
        private const int RECT_CORNERS = 4;
        private const int BOTTOM_LEFT_CORNER = 0;
        private const int TOP_LEFT_CORNER = 1;
        private const int CARD_PICTURE_WIDTH = 512;
        private const int CARD_PICTURE_HEIGHT = 560;
        private const float CARD_PICTURE_DELAY = 0.5f;
        private const string CARD_NAME_PREFIX = "Card_";
        private static readonly Vector2 CENTER = new Vector2(0.5f, 0.5f);
        private static readonly Vector4 CARD_LABEL_MARGIN = new Vector4(10f, 30f, 10f, 10f);
        private static readonly Color BOARD = new Color(0.06f, 0.08f, 0.14f, 0.88f);
        private static readonly Color IDLE = new Color(0.42f, 0.47f, 0.6f, 1f);
        private static readonly Color ACTIVE = new Color(0.25f, 0.6f, 1f, 1f);
        private static readonly Color TILE_LOCKED = new Color(0.2f, 0.21f, 0.26f, 1f);
        private static readonly Color TILE_LOCKED_ICON = new Color(1f, 1f, 1f, 0.3f);

        #endregion

        private struct Tile
        {
            public CustomizationSlot slot;
            public CustomizationPresenter.ItemEntry entry;
            public Button button;
            public Graphic icon;
        }

        [Header("References")]
        [SerializeField] private CustomizationShowcase showcase;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite backSprite;
        [SerializeField] private List<CategoryCard> cards = new List<CategoryCard>();

        private static ScreensType _returnTo = ScreensType.PLAY_MODE_SELECTION;
        private static string _openCharacter;
        private static int _openPreset = NO_PRESET;
        private CustomizationPresenter _presenter;
        private readonly Dictionary<string, GameObject> _models = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Button> _characterButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Image> _portraits = new Dictionary<string, Image>();
        private readonly Dictionary<CustomizationCategory, Button> _cardButtons = new Dictionary<CustomizationCategory, Button>();
        private readonly List<Button> _presetButtons = new List<Button>();
        private readonly List<Tile> _tiles = new List<Tile>();
        private readonly Dictionary<CustomizationCategory, RawImage> _cardPictures = new Dictionary<CustomizationCategory, RawImage>();
        private Coroutine _cardPicturesRoutine;
        private RectTransform _cardsPage;
        private RectTransform _editPage;
        private TextMeshProUGUI _subtitle;
        private ScrollRect _itemsScroll;
        private TextMeshProUGUI _info;
        private string _shownLayout;

        #region Public API

        public static void Open(ScreensType returnTo, float fadeSeconds) => Open(returnTo, fadeSeconds, null, NO_PRESET);

        public static void Open(ScreensType returnTo, float fadeSeconds, string character, int presetIndex)
        {
            _returnTo = returnTo;
            _openCharacter = character;
            _openPreset = presetIndex;
            if (MainMenuManager.HasInstance) MainMenuManager.Instance.TransitionBetweenScreens(ScreensType.CUSTOMIZATION, fadeSeconds);
        }

        #endregion

        #region Lifecycle

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _returnTo = ScreensType.PLAY_MODE_SELECTION;
            _openCharacter = null;
            _openPreset = NO_PRESET;
        }

        private void Awake()
        {
            if (font == null) font = MenuUiKit.FontNear(transform.root);
            LoadRoster();
            _presenter = new CustomizationPresenter(PlayerCustomization.Catalog, PlayerCustomization.Ledger, PlayerCustomization.Presets, RewardTable.Load(), _models.Keys);
            Build();
        }

        private void OnEnable()
        {
            _presenter.Changed += Refresh;
            PlayerCustomization.Changed += Refresh;
            SelectRequestedPreset();
            ShowCards(null);
        }

        private void OnDisable()
        {
            _presenter.Changed -= Refresh;
            PlayerCustomization.Changed -= Refresh;
            if (showcase != null) showcase.SetVisible(false);
        }

        private void SelectRequestedPreset()
        {
            if (_openCharacter != null) _presenter.SelectCharacter(_openCharacter);
            if (_openPreset != NO_PRESET) _presenter.SelectPreset(_openPreset);
            _openCharacter = null;
            _openPreset = NO_PRESET;
        }

        private void LoadRoster()
        {
            var roster = Resources.Load<MainMenuSelectionScreenCharacters>(ROSTER_RESOURCE);
            if (roster == null || roster.allMainMenuCharactersData == null) return;
            foreach (CharacterMenuData character in roster.allMainMenuCharactersData)
                if (character != null && character.Models != null && character.Models.Length > MENU_MODEL_INDEX && !_models.ContainsKey(character.CharacterName))
                    _models.Add(character.CharacterName, character.Models[MENU_MODEL_INDEX]);
        }

        #endregion

        #region Building

        private void Build()
        {
            var root = MenuUiKit.Stretch(MenuUiKit.Rect("Customization", transform));
            Button back = BuildHeader(root);
            _cardsPage = MenuUiKit.Stretch(MenuUiKit.Rect("Cards", root), 0f, HEADER_HEIGHT, 0f, 0f);
            _editPage = MenuUiKit.Stretch(MenuUiKit.Rect("Edit", root), 0f, HEADER_HEIGHT, 0f, 0f);
            BuildCards(_cardsPage);
            BuildCharacterColumn(_editPage);
            BuildItemsColumn(_editPage);
            BuildViewHint(_editPage);

            var screen = GetComponent<MenuScreen>();
            screen.backButton = back;
            foreach (CustomizationCategory category in _presenter.Categories)
                if (_cardButtons.TryGetValue(category, out Button card) && card.interactable)
                {
                    screen.defaultInteractable = card;
                    break;
                }
        }

        private Button BuildHeader(RectTransform root)
        {
            MenuUiKit.Background(Anchored(MenuUiKit.Rect("HeaderBoard", root), HALF_MARGIN, QUARTER_MARGIN, HEADER_BOARD_WIDTH, BACK_SIZE + HALF_MARGIN), BOARD);
            var back = Anchored(MenuUiKit.Rect("Back", root), MARGIN, HALF_MARGIN, BACK_SIZE, BACK_SIZE);
            var image = back.gameObject.AddComponent<Image>();
            image.sprite = backSprite;
            image.preserveAspect = true;
            image.color = backSprite != null ? Color.white : IDLE;
            var button = back.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(GoBack);
            if (backSprite == null) MenuUiKit.Stretch((RectTransform)MenuUiKit.Text(back, BACK_LABEL, TITLE_FONT_SIZE, Color.white, TextAlignmentOptions.Center, font).transform);

            float textLeft = MARGIN + HALF_MARGIN + BACK_SIZE;
            var title = MenuUiKit.Localized(MenuUiKit.Text(root, "", TITLE_FONT_SIZE, Color.white, TextAlignmentOptions.MidlineLeft, font), TITLE_KEY);
            Anchored((RectTransform)title.transform, textLeft, HALF_MARGIN, TITLE_WIDTH, BACK_SIZE * TITLE_HEIGHT_RATIO);
            _subtitle = MenuUiKit.Text(root, "", SUBTITLE_FONT_SIZE, MenuUiKit.Accent, TextAlignmentOptions.MidlineLeft, font);
            Anchored((RectTransform)_subtitle.transform, textLeft, HALF_MARGIN + BACK_SIZE * TITLE_HEIGHT_RATIO, TITLE_WIDTH, BACK_SIZE * SUBTITLE_HEIGHT_RATIO);
            return button;
        }

        private void BuildCards(RectTransform page)
        {
            var row = MenuUiKit.Rect("Row", page);
            int cardCount = _presenter.Categories.Count;
            row.anchorMin = row.anchorMax = row.pivot = CENTER;
            row.sizeDelta = new Vector2(CARD_WIDTH * cardCount + CARD_SPACING * Mathf.Max(0, cardCount - 1), CARD_HEIGHT * CARD_FOCUS_SCALE);
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = CARD_SPACING;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;

            for (int i = _presenter.Categories.Count - 1; i >= 0; i--)
                _cardButtons.Add(_presenter.Categories[i], BuildCard(row, _presenter.Categories[i]));
        }

        private Button BuildCard(Transform parent, CustomizationCategory category)
        {
            bool available = _presenter.HasSlots(category);
            Button card = MenuUiKit.Button(parent, string.Empty, () => ShowEditor(category), font, CARD_WIDTH, CARD_HEIGHT, IDLE);
            card.name = CARD_NAME_PREFIX + category;
            card.interactable = available;
            TextMeshProUGUI label = card.GetComponentInChildren<TextMeshProUGUI>(true);
            label.fontSize = CARD_FONT_SIZE;
            label.alignment = TextAlignmentOptions.Top;
            label.margin = CARD_LABEL_MARGIN;
            MenuUiKit.Localized(label, CATEGORY_KEY_PREFIX + category);

            RectTransform frame = MenuUiKit.Stretch(MenuUiKit.Rect("Image", card.transform), CARD_IMAGE_SIDE_INSET, CARD_IMAGE_TOP_INSET, CARD_IMAGE_SIDE_INSET, CARD_IMAGE_BOTTOM_INSET);
            Sprite sprite = CardImage(category);
            if (sprite != null)
            {
                var image = frame.gameObject.AddComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;
                if (!available) image.color = TILE_LOCKED_ICON;
            }
            else if (available)
            {
                var picture = MenuUiKit.Rect("Picture", frame).gameObject.AddComponent<RawImage>();
                picture.raycastTarget = false;
                picture.enabled = false;
                var fitter = picture.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = CARD_PICTURE_WIDTH / (float)CARD_PICTURE_HEIGHT;
                _cardPictures.Add(category, picture);
            }
            if (!available)
            {
                var note = MenuUiKit.Localized(MenuUiKit.Text(card.transform, "", CARD_NOTE_FONT_SIZE, MenuUiKit.Muted, TextAlignmentOptions.Bottom, font), COMING_SOON_KEY);
                MenuUiKit.Stretch((RectTransform)note.transform, CARD_NOTE_INSET, CARD_NOTE_INSET, CARD_NOTE_INSET, CARD_NOTE_BOTTOM_INSET);
            }

            var focus = card.gameObject.AddComponent<CustomizationTile>();
            focus.Focused += () => SetCardFocus(card, true);
            focus.Unfocused += () => SetCardFocus(card, false);
            return card;
        }

        private void BuildCharacterColumn(RectTransform page)
        {
            var board = Anchored(MenuUiKit.Rect("CharactersBoard", page), MARGIN, 0f, CHARACTER_COLUMN_WIDTH + BOARD_EXTRA_WIDTH, 0f, stretchHeight: true, bottom: MARGIN);
            MenuUiKit.Background(board, BOARD);
            var column = MenuUiKit.Stretch(MenuUiKit.Column(board, "Characters", COLUMN_SPACING, new RectOffset(BOARD_PADDING, BOARD_PADDING, BOARD_PADDING, BOARD_PADDING)));
            foreach (string character in _presenter.Characters)
            {
                string captured = character;
                Button button = MenuUiKit.Button(column, CustomizationText.CharacterLabel(character), () => _presenter.SelectCharacter(captured), font, CHARACTER_COLUMN_WIDTH, CHARACTER_BUTTON_HEIGHT, IDLE);
                TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
                label.enableAutoSizing = true;
                label.fontSizeMin = CHARACTER_MIN_FONT_SIZE;
                label.fontSizeMax = CHARACTER_FONT_SIZE;
                label.alignment = TextAlignmentOptions.MidlineLeft;
                label.margin = new Vector4(CHARACTER_BUTTON_HEIGHT + CHARACTER_LABEL_PADDING, 0f, CHARACTER_LABEL_PADDING, 0f);
                var portrait = Anchored(MenuUiKit.Rect("Portrait", button.transform), PORTRAIT_INSET, PORTRAIT_INSET, CHARACTER_BUTTON_HEIGHT - PORTRAIT_INSET * 2f, CHARACTER_BUTTON_HEIGHT - PORTRAIT_INSET * 2f).gameObject.AddComponent<Image>();
                portrait.preserveAspect = true;
                portrait.raycastTarget = false;
                _characterButtons.Add(character, button);
                _portraits.Add(character, portrait);
            }

            var presetLabel = MenuUiKit.Localized(MenuUiKit.Text(column, "", LABEL_FONT_SIZE, MenuUiKit.Muted, TextAlignmentOptions.BottomLeft, font), PRESET_KEY);
            presetLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = PRESET_LABEL_HEIGHT;
            var presets = MenuUiKit.RowOf(column, "Presets", PRESET_BUTTON_SIZE, COLUMN_SPACING);
            presets.GetComponent<LayoutElement>().flexibleHeight = 0f;
            presets.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            for (int i = 0; i < _presenter.PresetCount; i++)
            {
                int captured = i;
                Button preset = MenuUiKit.Button(presets, (i + 1).ToString(), () => _presenter.SelectPreset(captured), font, PRESET_BUTTON_SIZE, PRESET_BUTTON_SIZE, IDLE);
                preset.GetComponentInChildren<TextMeshProUGUI>(true).fontSize = CHARACTER_FONT_SIZE;
                _presetButtons.Add(preset);
            }
        }

        private void BuildItemsColumn(RectTransform page)
        {
            float left = MARGIN + CHARACTER_COLUMN_WIDTH + BOARD_EXTRA_WIDTH + COLUMN_GAP;
            var board = Anchored(MenuUiKit.Rect("ItemsBoard", page), left, 0f, ITEMS_COLUMN_WIDTH + BOARD_EXTRA_WIDTH, 0f, stretchHeight: true, bottom: MARGIN + INFO_HEIGHT + INFO_GAP);
            MenuUiKit.Background(board, BOARD);
            RectTransform content = MenuUiKit.ScrollList(MenuUiKit.Stretch(MenuUiKit.Rect("Scroll", board), SCROLL_INSET, SCROLL_INSET, SCROLL_INSET, SCROLL_INSET), "Items");
            _itemsScroll = content.GetComponentInParent<ScrollRect>();
            MenuUiKit.Stretch((RectTransform)_itemsScroll.transform);
            _itemsScroll.GetComponent<Image>().color = Color.clear;
            content.GetComponent<VerticalLayoutGroup>().spacing = ITEMS_SPACING;

            var infoBoard = MenuUiKit.Rect("InfoBoard", page);
            infoBoard.anchorMin = infoBoard.anchorMax = infoBoard.pivot = Vector2.zero;
            infoBoard.anchoredPosition = new Vector2(left, MARGIN);
            infoBoard.sizeDelta = new Vector2(INFO_WIDTH, INFO_HEIGHT);
            MenuUiKit.Background(infoBoard, BOARD);
            _info = MenuUiKit.Text(infoBoard, "", INFO_FONT_SIZE, Color.white, TextAlignmentOptions.MidlineLeft, font);
            MenuUiKit.Stretch((RectTransform)_info.transform, INFO_PADDING, 0f, INFO_PADDING, 0f);
        }

        private void BuildViewHint(RectTransform page)
        {
            var hint = MenuUiKit.Localized(MenuUiKit.Text(page, "", HINT_FONT_SIZE, MenuUiKit.Muted, TextAlignmentOptions.TopRight, font), VIEW_HINT_KEY);
            hint.raycastTarget = false;
            var rect = (RectTransform)hint.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.anchoredPosition = new Vector2(-MARGIN, -HALF_MARGIN);
            rect.sizeDelta = new Vector2(HINT_WIDTH, HINT_HEIGHT);
        }

        #endregion

        #region Pages

        private void ShowCards(CustomizationCategory? focus)
        {
            _cardsPage.gameObject.SetActive(true);
            _editPage.gameObject.SetActive(false);
            _subtitle.text = string.Empty;
            if (showcase != null) showcase.SetVisible(false);
            if (_cardPicturesRoutine != null) StopCoroutine(_cardPicturesRoutine);
            if (isActiveAndEnabled) _cardPicturesRoutine = StartCoroutine(_RefreshCardPictures());
            Button selected = focus.HasValue && _cardButtons.TryGetValue(focus.Value, out Button card) ? card : GetComponent<MenuScreen>().defaultInteractable as Button;
            Select(selected);
        }

        private void ShowEditor(CustomizationCategory category)
        {
            _cardsPage.gameObject.SetActive(false);
            _editPage.gameObject.SetActive(true);
            _subtitle.text = LocalizationManager.Localize(CATEGORY_KEY_PREFIX + category);
            if (showcase != null) showcase.SetVisible(true);
            _shownLayout = null;
            _presenter.SelectCategory(category);
            if (_characterButtons.TryGetValue(_presenter.Character ?? string.Empty, out Button first)) Select(first);
        }

        private void GoBack()
        {
            if (_editPage.gameObject.activeSelf)
            {
                ShowCards(_presenter.Category);
                return;
            }
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (MainMenuManager.HasInstance) MainMenuManager.Instance.TransitionBetweenScreens(_returnTo, SCREEN_TRANSITION_SECONDS);
        }

        private static void Select(Selectable selectable)
        {
            if (selectable != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }

        private IEnumerator _RefreshCardPictures()
        {
            yield return new WaitForSecondsRealtime(CARD_PICTURE_DELAY);
            _cardPicturesRoutine = null;
            if (_cardsPage.gameObject.activeSelf) RefreshCardPictures();
        }

        private void RefreshCardPictures()
        {
            if (showcase == null || _presenter.Character == null || !_models.TryGetValue(_presenter.Character, out GameObject model)) return;
            CustomizationPreset preset = _presenter.Preset;
            foreach (KeyValuePair<CustomizationCategory, RawImage> pair in _cardPictures)
            {
                if (pair.Value.texture != null) Destroy(pair.Value.texture);
                pair.Value.texture = showcase.Snapshot(model, preset, pair.Key, CARD_PICTURE_WIDTH, CARD_PICTURE_HEIGHT);
                pair.Value.enabled = true;
            }
        }

        private static void SetCardFocus(Button card, bool focused)
        {
            card.transform.localScale = Vector3.one * (focused && card.interactable ? CARD_FOCUS_SCALE : 1f);
            card.targetGraphic.color = focused && card.interactable ? ACTIVE : IDLE;
        }

        #endregion

        #region Refreshing

        private void Refresh()
        {
            if (_presenter.Character == null) return;
            foreach (KeyValuePair<string, Button> pair in _characterButtons) Tint(pair.Value, pair.Key == _presenter.Character);
            foreach (KeyValuePair<string, Image> pair in _portraits) ShowPortrait(pair.Value, pair.Key);
            for (int i = 0; i < _presetButtons.Count; i++) Tint(_presetButtons[i], i == _presenter.PresetIndex);
            if (!_editPage.gameObject.activeSelf) return;

            string layout = $"{_presenter.Character}|{_presenter.PresetIndex}|{_presenter.Category}";
            if (layout != _shownLayout)
            {
                _shownLayout = layout;
                BuildTiles();
            }
            else RefreshTiles();
            ShowModel(_presenter.Preset);
            ShowInfo(EquippedEntry());
        }

        private void BuildTiles()
        {
            RectTransform content = _itemsScroll.content;
            MenuUiKit.Clear(content);
            _tiles.Clear();
            foreach (CustomizationSlot slot in _presenter.SlotsInCategory())
            {
                var header = MenuUiKit.Text(content, CustomizationText.NameOf(slot), LABEL_FONT_SIZE, MenuUiKit.Accent, TextAlignmentOptions.BottomLeft, font);
                header.gameObject.AddComponent<LayoutElement>().preferredHeight = SLOT_HEADER_HEIGHT;
                List<CustomizationPresenter.ItemEntry> entries = _presenter.ItemsIn(slot);
                RectTransform grid = TileGrid(content, entries.Count);
                foreach (CustomizationPresenter.ItemEntry entry in entries)
                    _tiles.Add(CreateTile(grid, slot, entry, _tiles.Count));
            }
            content.anchoredPosition = Vector2.zero;
            RefreshTiles();
        }

        private static RectTransform TileGrid(Transform parent, int count)
        {
            var rect = MenuUiKit.Rect("Grid", parent);
            var grid = rect.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(TILE_SIZE, TILE_SIZE);
            grid.spacing = new Vector2(TILE_SPACING, TILE_SPACING);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = ITEM_COLUMNS;
            int rows = Mathf.CeilToInt(count / (float)ITEM_COLUMNS);
            rect.gameObject.AddComponent<LayoutElement>().preferredHeight = rows * TILE_SIZE + Mathf.Max(0, rows - 1) * TILE_SPACING;
            return rect;
        }

        private Tile CreateTile(Transform grid, CustomizationSlot slot, CustomizationPresenter.ItemEntry entry, int index)
        {
            CustomizationItem item = entry.item;
            Button button = MenuUiKit.Button(grid, string.Empty, () => _presenter.Equip(slot, item), font, TILE_SIZE, TILE_SIZE, IDLE);
            Graphic icon = null;
            if (item != null && item.Icon != null)
            {
                var image = MenuUiKit.Stretch(MenuUiKit.Rect("Icon", button.transform), TILE_ICON_INSET, TILE_ICON_INSET, TILE_ICON_INSET, TILE_LABEL_HEIGHT).gameObject.AddComponent<Image>();
                image.sprite = item.Icon;
                image.preserveAspect = true;
                image.raycastTarget = false;
                icon = image;
            }
            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            label.fontSize = TILE_FONT_SIZE;
            label.enableWordWrapping = true;
            label.alignment = icon != null ? TextAlignmentOptions.Bottom : TextAlignmentOptions.Center;
            label.margin = Vector4.one * TILE_LABEL_PADDING;
            label.text = item != null ? CustomizationText.NameOf(item) : LocalizationManager.Localize(NONE_KEY);
            if (!entry.unlocked) label.text += "\n" + LockText(entry);

            var tile = button.gameObject.AddComponent<CustomizationTile>();
            tile.Focused += () => OnTileFocused(index);
            tile.Unfocused += OnTileUnfocused;
            return new Tile { slot = slot, entry = entry, button = button, icon = icon };
        }

        private void RefreshTiles()
        {
            var entriesBySlot = new Dictionary<CustomizationSlot, List<CustomizationPresenter.ItemEntry>>();
            var positions = new Dictionary<CustomizationSlot, int>();
            for (int i = 0; i < _tiles.Count; i++)
            {
                Tile tile = _tiles[i];
                if (!entriesBySlot.TryGetValue(tile.slot, out List<CustomizationPresenter.ItemEntry> entries))
                {
                    entries = _presenter.ItemsIn(tile.slot);
                    entriesBySlot.Add(tile.slot, entries);
                    positions.Add(tile.slot, 0);
                }
                int position = positions[tile.slot]++;
                if (position < entries.Count) tile.entry = entries[position];
                _tiles[i] = tile;
                tile.button.targetGraphic.color = tile.entry.equipped ? ACTIVE : tile.entry.unlocked ? IDLE : TILE_LOCKED;
                if (tile.icon != null) tile.icon.color = tile.entry.unlocked ? Color.white : TILE_LOCKED_ICON;
            }
        }

        private void OnTileFocused(int index)
        {
            if (index >= _tiles.Count) return;
            Tile tile = _tiles[index];
            KeepVisible((RectTransform)tile.button.transform);
            CustomizationPreset preview = _presenter.Preset.Clone();
            if (tile.entry.item != null) preview.Set(tile.slot.Id, tile.entry.item.Id);
            else preview.Clear(tile.slot.Id);
            ShowModel(preview);
            ShowInfo(tile.entry);
        }

        private void OnTileUnfocused()
        {
            if (_presenter.Character == null || !_editPage.gameObject.activeSelf) return;
            ShowModel(_presenter.Preset);
            ShowInfo(EquippedEntry());
        }

        private void KeepVisible(RectTransform item)
        {
            RectTransform viewport = _itemsScroll.viewport;
            RectTransform content = _itemsScroll.content;
            var corners = new Vector3[RECT_CORNERS];
            item.GetWorldCorners(corners);
            float bottom = viewport.InverseTransformPoint(corners[BOTTOM_LEFT_CORNER]).y;
            float top = viewport.InverseTransformPoint(corners[TOP_LEFT_CORNER]).y;
            Rect view = viewport.rect;
            if (top > view.yMax) content.anchoredPosition -= new Vector2(0f, top - view.yMax);
            else if (bottom < view.yMin) content.anchoredPosition += new Vector2(0f, view.yMin - bottom);
        }

        private void ShowModel(CustomizationPreset preset)
        {
            if (showcase == null) return;
            _models.TryGetValue(_presenter.Character, out GameObject model);
            showcase.Focus(_presenter.Category);
            showcase.Show(model, preset);
        }

        private void ShowPortrait(Image portrait, string character)
        {
            CustomizationPreset preset = PlayerCustomization.Presets.Selected(character);
            Sprite sprite = null;
            foreach (CustomizationSlot slot in PlayerCustomization.Catalog.SlotsIn(CustomizationCategory.CHARACTER))
            {
                CustomizationItem item = PlayerCustomization.EquippedIn<CustomizationItem>(preset, slot);
                if (item == null || item.Icon == null) continue;
                sprite = item.Icon;
                break;
            }
            portrait.sprite = sprite;
            portrait.enabled = sprite != null;
        }

        private void ShowInfo(CustomizationPresenter.ItemEntry? entry)
        {
            if (!entry.HasValue)
            {
                _info.text = string.Empty;
                return;
            }
            CustomizationPresenter.ItemEntry shown = entry.Value;
            string name = shown.item != null ? CustomizationText.NameOf(shown.item) : LocalizationManager.Localize(NONE_KEY);
            string state = shown.equipped ? LocalizationManager.Localize(EQUIPPED_KEY)
                : shown.unlocked ? LocalizationManager.Localize(UNLOCKED_KEY)
                : shown.unlockLevel != RewardTable.NO_LEVEL ? LocalizationManager.Localize(UNLOCKS_AT_KEY, shown.unlockLevel)
                : LocalizationManager.Localize(LOCKED_KEY);
            _info.text = $"{name}  <color=#{ColorUtility.ToHtmlStringRGB(shown.unlocked ? MenuUiKit.Good : MenuUiKit.Accent)}>{state}</color>";
        }

        private CustomizationPresenter.ItemEntry? EquippedEntry()
        {
            foreach (CustomizationPresenter.ItemEntry entry in _presenter.Items())
                if (entry.equipped) return entry;
            return null;
        }

        private Sprite CardImage(CustomizationCategory category)
        {
            foreach (CategoryCard card in cards)
                if (card.category == category) return card.image;
            return null;
        }

        #endregion

        #region Helpers

        private static string LockText(CustomizationPresenter.ItemEntry entry) =>
            entry.unlockLevel != RewardTable.NO_LEVEL ? LocalizationManager.Localize(LEVEL_TAG_KEY, entry.unlockLevel) : LocalizationManager.Localize(LOCKED_KEY);

        private static void Tint(Button button, bool active) => button.targetGraphic.color = active ? ACTIVE : IDLE;

        private static RectTransform Anchored(RectTransform rect, float left, float top, float width, float height, bool stretchHeight = false, float bottom = 0f)
        {
            rect.anchorMin = new Vector2(0f, stretchHeight ? 0f : 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.offsetMin = new Vector2(left, stretchHeight ? bottom : -top - height);
            rect.offsetMax = new Vector2(left + width, -top);
            return rect;
        }

        #endregion
    }
}
