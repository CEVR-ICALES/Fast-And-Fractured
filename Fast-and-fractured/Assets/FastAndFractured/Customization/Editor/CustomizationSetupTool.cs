using System.Collections.Generic;
using System.IO;
using System.Linq;
using FastAndFractured.Customization;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

namespace FastAndFractured.EditorTools
{
    public static class CustomizationSetupTool
    {
        private const string CHARACTER_SKIN = CustomizationSprites.CHARACTER_SKIN_SLOT;
        private const string CHARACTER_HEAD = "CharacterHead";
        private const string CHARACTER_FACE = "CharacterFace";
        private const string VEHICLE_SKIN = "VehicleSkin";
        private const string WHEELS_SKIN = "WheelsSkin";
        private const string VEHICLE_TOP = "VehicleTop";
        private const string ANCHOR_PREFIX = "[Anchor] ";

        private const string PEPE = "Pepe";
        private const string JOSEFINO = "Josefino";
        private const string MARIA_ANTONIA = "MariaAntonia";
        private const string EVERYONE = null;

        private const string MENU = "Tools/Fast And Fractured/Customization/";
        private const string DATA_FOLDER = "Assets/FastAndFractured/Customization/Data";
        private const string SLOTS_FOLDER = DATA_FOLDER + "/Slots";
        private const string ITEMS_FOLDER = DATA_FOLDER + "/Items";
        private const string SKINS_FOLDER = DATA_FOLDER + "/Skins";
        private const string PLACEHOLDERS_FOLDER = "Assets/FastAndFractured/Customization/Prefabs/Placeholders";
        private const string RESOURCES_FOLDER = "Assets/FastAndFractured/Resources/Customization";
        private const string CATALOG_PATH = RESOURCES_FOLDER + "/CustomizationCatalog.asset";
        private const string REWARDS_PATH = RESOURCES_FOLDER + "/RewardTable.asset";
        private const string CHARACTERS_RESOURCE = "CharactersSkins/ListOfCharactersData";
        private const string MENU_MODELS_FOLDER = "Assets/FastAndFractured/!Environment/Scenes/!MainMenuPostRelease/MainMenuAssets/Prefabs/MenuCarsPrefabs";
        private const string ICONS_RESOURCE_FOLDER = "Assets/FastAndFractured/Resources/PlayerIcons";
        private const string ASSET_EXTENSION = ".asset";
        private const string PREFAB_EXTENSION = ".prefab";
        private const string MATERIAL_EXTENSION = ".mat";
        private const string TEXTURE_EXTENSION = ".png";
        private const string ID_SEPARATOR = ".";
        private const string VARIANT_FOLDER_PREFIX = "/_";
        private const string SLOT_KEY_PREFIX = "Customization.Slot.";
        private const string ITEM_KEY_PREFIX = "Customization.Item.";
        private const string WHITE_SKIN_KEY = "Customization.Skin.White";
        private const string WHITE_SKIN_SUFFIX = "White";
        private const string LIT_SHADER = "HDRP/Lit";
        private const string BASE_COLOR = "_BaseColor";
        private const string BASE_COLOR_MAP = "_BaseColorMap";
        private const string METALLIC = "_Metallic";
        private const string SMOOTHNESS = "_Smoothness";
        private const string CHARACTER_VISUALS = "Visuals/Character";
        private const string CHASSIS_VISUALS = "Visuals/Chassis";
        private const string WHEELS_VISUALS = "Visuals/WheelsVisuals";
        private const int GOLD_VARIANT = 2;
        private const float MIN_HEAD_HEIGHT = 0.2f;
        private const float FACE_HEIGHT = 0.1f;
        private const float FACE_HALF_WIDTH = 0.1f;
        private const float FACE_BAND = 0.05f;
        private const float FACE_MARGIN = 0.03f;
        private const float HEAD_WEIGHT = 0.5f;
        private const float HEAD_BONE_MATCH_DISTANCE = 0.01f;
        private const float REFERENCE_HEAD_WIDTH = 0.26f;
        private const float VEHICLE_COPY_SCALE = 3f;
        private const float FLAG_POLE_HALF_HEIGHT = 0.4f;
        private const float FLAG_CLOTH_DEPTH = 0.02f;
        private const float FLAG_EMBLEM_DEPTH = 0.026f;
        private static readonly Vector2 FLAG_CENTER = new Vector2(0.19f, 0.68f);
        private static readonly Vector2 FLAG_SIZE = new Vector2(0.36f, 0.22f);
        private const float WHITE_SKIN_FLOOR = 0.62f;
        private const float WHITE_SKIN_SMOOTHNESS = 0.65f;
        private static readonly Color WHITE_SKIN_TINT = new Color(1f, 0.98f, 0.95f, 1f);
        private static readonly string[] HEAD_BONES = { "head", "mixamorig:Head" };
        private static readonly string[] HEAD_DEFORM_BONES = { "DEF-spine.006" };
        private static readonly (string left, string right)[] SHOULDER_BONES = { ("DEF-upper_arm.L", "DEF-upper_arm.R"), ("mixamorig:LeftArm", "mixamorig:RightArm") };
        private static readonly string[] VARIANT_NAME_KEYS = { "Customization.Skin.Default", "Customization.Skin.Alternative", "Customization.Skin.Gold" };

        private static readonly (string id, CustomizationCategory category, bool required)[] SLOTS =
        {
            (CHARACTER_SKIN, CustomizationCategory.CHARACTER, true),
            (CHARACTER_HEAD, CustomizationCategory.CHARACTER, false),
            (CHARACTER_FACE, CustomizationCategory.CHARACTER, false),
            (VEHICLE_SKIN, CustomizationCategory.VEHICLE, true),
            (WHEELS_SKIN, CustomizationCategory.VEHICLE, true),
            (VEHICLE_TOP, CustomizationCategory.VEHICLE, false),
        };

        private static readonly (string slot, string folder)[] LEGACY_PARTS =
        {
            (CHARACTER_SKIN, LevelConstants.CHARACTER_MATERIALS_FOLDER),
            (VEHICLE_SKIN, LevelConstants.CHASSIS_MATERIALS_FOLDER),
            (WHEELS_SKIN, LevelConstants.WHEElS_MATERIALS_FOLDER),
        };

        #region Planned accessories

        private readonly struct Swatch
        {
            public readonly string Name;
            public readonly Color Color;

            public Swatch(string name, Color color)
            {
                Name = name;
                Color = color;
            }
        }

        private readonly struct Part
        {
            public readonly PrimitiveType Shape;
            public readonly Swatch Swatch;
            public readonly Vector3 Position;
            public readonly Vector3 Scale;
            public readonly Vector3 Rotation;

            public Part(PrimitiveType shape, Swatch swatch, Vector3 position, Vector3 scale, Vector3 rotation = default)
            {
                Shape = shape;
                Swatch = swatch;
                Position = position;
                Scale = scale;
                Rotation = rotation;
            }
        }

        private readonly struct Placement
        {
            public readonly string SlotId;
            public readonly string Prefab;
            public readonly float Scale;

            public Placement(string slotId, string prefab, float scale = 1f)
            {
                SlotId = slotId;
                Prefab = prefab;
                Scale = scale;
            }
        }

        private readonly struct Accessory
        {
            public readonly string Id;
            public readonly string NameKey;
            public readonly string Owner;
            public readonly bool UnlockedByDefault;
            public readonly Placement[] Placements;

            public Accessory(string id, string name, string owner, params Placement[] placements) : this(id, name, owner, false, placements) { }

            public Accessory(string id, string name, string owner, bool unlockedByDefault, params Placement[] placements)
            {
                Id = id;
                NameKey = ITEM_KEY_PREFIX + name;
                Owner = owner;
                UnlockedByDefault = unlockedByDefault;
                Placements = placements;
            }
        }

        private static readonly Swatch WHITE = new Swatch("White", new Color(0.95f, 0.95f, 0.92f));
        private static readonly Swatch RED = new Swatch("Red", new Color(0.8f, 0.1f, 0.1f));
        private static readonly Swatch GOLD = new Swatch("Gold", new Color(1f, 0.75f, 0.2f));
        private static readonly Swatch BLACK = new Swatch("Black", new Color(0.08f, 0.08f, 0.1f));
        private static readonly Swatch BROWN = new Swatch("Brown", new Color(0.4f, 0.24f, 0.12f));
        private static readonly Swatch GREY = new Swatch("Grey", new Color(0.55f, 0.57f, 0.6f));
        private static readonly Swatch PINK = new Swatch("Pink", new Color(1f, 0.45f, 0.7f));
        private static readonly Swatch YELLOW = new Swatch("Yellow", new Color(1f, 0.9f, 0.3f));
        private static readonly Swatch BLUE = new Swatch("Blue", new Color(0.1f, 0.3f, 0.9f));
        private static readonly Swatch SKY = new Swatch("Sky", new Color(0.35f, 0.75f, 1f));

        private static readonly Dictionary<string, Part[]> PLACEHOLDER_SHAPES = new Dictionary<string, Part[]>
        {
            ["PepeHat"] = new[]
            {
                new Part(PrimitiveType.Cylinder, GREY, new Vector3(0f, 0.02f, 0f), new Vector3(0.26f, 0.025f, 0.26f)),
                new Part(PrimitiveType.Cube, GREY, new Vector3(0f, 0.005f, 0.14f), new Vector3(0.2f, 0.015f, 0.1f)),
            },
            ["ChickenHat"] = new[]
            {
                new Part(PrimitiveType.Sphere, WHITE, new Vector3(0f, 0.06f, 0f), new Vector3(0.26f, 0.2f, 0.3f)),
                new Part(PrimitiveType.Cube, RED, new Vector3(0f, 0.18f, 0f), new Vector3(0.03f, 0.1f, 0.14f)),
                new Part(PrimitiveType.Cube, YELLOW, new Vector3(0f, 0.06f, 0.17f), new Vector3(0.06f, 0.04f, 0.08f)),
            },
            ["GoldenMustache"] = new[]
            {
                new Part(PrimitiveType.Cube, GOLD, Vector3.zero, new Vector3(0.14f, 0.03f, 0.03f)),
                new Part(PrimitiveType.Sphere, GOLD, new Vector3(-0.08f, 0.015f, 0f), new Vector3(0.04f, 0.04f, 0.04f)),
                new Part(PrimitiveType.Sphere, GOLD, new Vector3(0.08f, 0.015f, 0f), new Vector3(0.04f, 0.04f, 0.04f)),
            },
            ["CatEars"] = new[]
            {
                new Part(PrimitiveType.Cube, BLACK, new Vector3(-0.08f, 0.03f, 0f), new Vector3(0.07f, 0.07f, 0.02f), new Vector3(0f, 0f, 45f)),
                new Part(PrimitiveType.Cube, BLACK, new Vector3(0.08f, 0.03f, 0f), new Vector3(0.07f, 0.07f, 0.02f), new Vector3(0f, 0f, 45f)),
                new Part(PrimitiveType.Cube, PINK, new Vector3(-0.08f, 0.03f, 0.012f), new Vector3(0.04f, 0.04f, 0.01f), new Vector3(0f, 0f, 45f)),
                new Part(PrimitiveType.Cube, PINK, new Vector3(0.08f, 0.03f, 0.012f), new Vector3(0.04f, 0.04f, 0.01f), new Vector3(0f, 0f, 45f)),
            },
            ["Tricorn"] = new[]
            {
                new Part(PrimitiveType.Cylinder, BLACK, new Vector3(0f, 0.015f, 0f), new Vector3(0.34f, 0.015f, 0.34f)),
                new Part(PrimitiveType.Cylinder, BLACK, new Vector3(0f, 0.06f, 0f), new Vector3(0.22f, 0.05f, 0.22f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(0f, 0.04f, 0.16f), new Vector3(0.14f, 0.05f, 0.02f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(-0.14f, 0.04f, -0.08f), new Vector3(0.14f, 0.05f, 0.02f), new Vector3(0f, 60f, 0f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(0.14f, 0.04f, -0.08f), new Vector3(0.14f, 0.05f, 0.02f), new Vector3(0f, -60f, 0f)),
            },
            ["Crown"] = new[]
            {
                new Part(PrimitiveType.Cylinder, GOLD, new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.03f, 0.24f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(0f, 0.09f, 0.11f), new Vector3(0.04f, 0.07f, 0.04f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(0.11f, 0.09f, 0f), new Vector3(0.04f, 0.07f, 0.04f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(-0.11f, 0.09f, 0f), new Vector3(0.04f, 0.07f, 0.04f)),
                new Part(PrimitiveType.Cube, GOLD, new Vector3(0f, 0.09f, -0.11f), new Vector3(0.04f, 0.07f, 0.04f)),
                new Part(PrimitiveType.Sphere, RED, new Vector3(0f, 0.04f, 0.125f), new Vector3(0.04f, 0.04f, 0.02f)),
            },
            ["Axe"] = new[]
            {
                new Part(PrimitiveType.Cube, GREY, new Vector3(0f, 0.04f, 0f), new Vector3(0.02f, 0.12f, 0.18f)),
                new Part(PrimitiveType.Cube, BROWN, new Vector3(0f, 0.18f, -0.05f), new Vector3(0.035f, 0.035f, 0.35f), new Vector3(-30f, 0f, 0f)),
            },
            ["SantaHat"] = new[]
            {
                new Part(PrimitiveType.Cylinder, WHITE, new Vector3(0f, 0.015f, 0f), new Vector3(0.27f, 0.025f, 0.27f)),
                new Part(PrimitiveType.Cylinder, RED, new Vector3(0f, 0.11f, -0.02f), new Vector3(0.22f, 0.09f, 0.22f), new Vector3(-20f, 0f, 0f)),
                new Part(PrimitiveType.Sphere, WHITE, new Vector3(0f, 0.2f, -0.09f), new Vector3(0.07f, 0.07f, 0.07f)),
            },
            ["SantaBeard"] = new[]
            {
                new Part(PrimitiveType.Sphere, WHITE, new Vector3(0f, -0.06f, 0f), new Vector3(0.17f, 0.15f, 0.06f)),
            },
            ["PinkBow"] = new[]
            {
                new Part(PrimitiveType.Cube, PINK, new Vector3(-0.06f, 0.03f, 0f), new Vector3(0.1f, 0.08f, 0.03f), new Vector3(0f, 0f, 20f)),
                new Part(PrimitiveType.Cube, PINK, new Vector3(0.06f, 0.03f, 0f), new Vector3(0.1f, 0.08f, 0.03f), new Vector3(0f, 0f, -20f)),
                new Part(PrimitiveType.Sphere, PINK, new Vector3(0f, 0.03f, 0f), new Vector3(0.045f, 0.045f, 0.045f)),
            },
            ["Halo"] = new[]
            {
                new Part(PrimitiveType.Cylinder, YELLOW, new Vector3(0f, 0.12f, 0f), new Vector3(0.26f, 0.008f, 0.26f)),
            },
            ["BullHorns"] = new[]
            {
                new Part(PrimitiveType.Capsule, WHITE, new Vector3(-0.12f, 0.04f, 0f), new Vector3(0.04f, 0.08f, 0.04f), new Vector3(0f, 0f, 55f)),
                new Part(PrimitiveType.Capsule, WHITE, new Vector3(0.12f, 0.04f, 0f), new Vector3(0.04f, 0.08f, 0.04f), new Vector3(0f, 0f, -55f)),
            },
            ["QuixoteHelmet"] = new[]
            {
                new Part(PrimitiveType.Sphere, GREY, new Vector3(0f, 0.02f, 0f), new Vector3(0.24f, 0.18f, 0.26f)),
                new Part(PrimitiveType.Cylinder, GREY, new Vector3(0f, -0.01f, 0f), new Vector3(0.38f, 0.008f, 0.38f)),
                new Part(PrimitiveType.Sphere, GOLD, new Vector3(0f, 0.12f, 0f), new Vector3(0.04f, 0.04f, 0.04f)),
            },
            ["SurfBoard"] = new[]
            {
                new Part(PrimitiveType.Capsule, SKY, new Vector3(0f, 0.06f, 0f), new Vector3(0.55f, 1f, 0.08f), new Vector3(90f, 0f, 0f)),
                new Part(PrimitiveType.Cube, RED, new Vector3(0f, 0.1f, 0f), new Vector3(0.08f, 0.01f, 1.6f)),
            },
            ["FlagSpain"] = Flag(Stripes(RED, YELLOW, YELLOW, RED)),
            ["FlagJapan"] = Flag(Stripes(WHITE), Emblem(PrimitiveType.Cylinder, RED, new Vector2(0f, 0f), new Vector3(0.12f, FLAG_EMBLEM_DEPTH, 0.12f), new Vector3(90f, 0f, 0f))),
            ["FlagChina"] = Flag(Stripes(RED), Emblem(PrimitiveType.Cube, YELLOW, new Vector2(-0.11f, 0.05f), new Vector3(0.05f, 0.05f, FLAG_EMBLEM_DEPTH), new Vector3(0f, 0f, 45f))),
            ["FlagRussia"] = Flag(Stripes(WHITE, BLUE, RED)),
            ["FlagAndorra"] = Flag(Columns(BLUE, YELLOW, RED)),
            ["FlagUsa"] = Flag(Stripes(RED, WHITE, RED, WHITE, RED, WHITE, RED),
                Emblem(PrimitiveType.Cube, BLUE, new Vector2(-0.095f, 0.047f), new Vector3(0.17f, 0.126f, FLAG_EMBLEM_DEPTH))),
            ["CagaTio"] = new[]
            {
                new Part(PrimitiveType.Cylinder, BROWN, new Vector3(0f, 0.25f, 0f), new Vector3(0.3f, 0.3f, 0.3f), new Vector3(90f, 0f, 0f)),
                new Part(PrimitiveType.Cylinder, BROWN, new Vector3(-0.1f, 0.1f, 0.2f), new Vector3(0.06f, 0.08f, 0.06f)),
                new Part(PrimitiveType.Cylinder, BROWN, new Vector3(0.1f, 0.1f, 0.2f), new Vector3(0.06f, 0.08f, 0.06f)),
                new Part(PrimitiveType.Sphere, WHITE, new Vector3(-0.06f, 0.3f, 0.31f), new Vector3(0.05f, 0.05f, 0.02f)),
                new Part(PrimitiveType.Sphere, WHITE, new Vector3(0.06f, 0.3f, 0.31f), new Vector3(0.05f, 0.05f, 0.02f)),
                new Part(PrimitiveType.Cylinder, RED, new Vector3(0f, 0.43f, 0.22f), new Vector3(0.16f, 0.07f, 0.16f), new Vector3(-30f, 0f, 0f)),
            },
        };

        private static readonly Accessory[] ACCESSORIES =
        {
            new Accessory("PepeHat", "PepeHat", PEPE, true, Head("PepeHat")),
            new Accessory("ChickenHat", "ChickenHat", EVERYONE, Head("ChickenHat")),
            new Accessory("GoldenMustache", "GoldenMustache", JOSEFINO, Face("GoldenMustache")),
            new Accessory("GoldenMustache.Vehicle", "GoldenMustache", JOSEFINO, VehicleCopy("GoldenMustache")),
            new Accessory("CatEars", "CatEars", MARIA_ANTONIA, Head("CatEars")),
            new Accessory("CatEars.Vehicle", "CatEars", MARIA_ANTONIA, VehicleCopy("CatEars")),
            new Accessory("Tricorn", "Tricorn", EVERYONE, Head("Tricorn")),
            new Accessory("Crown", "Crown", EVERYONE, Head("Crown")),
            new Accessory("Axe", "Axe", EVERYONE, Head("Axe")),
            new Accessory("SantaHat", "SantaHat", EVERYONE, Head("SantaHat"), Face("SantaBeard")),
            new Accessory("PinkBow", "PinkBow", EVERYONE, Head("PinkBow")),
            new Accessory("PinkBow.Vehicle", "PinkBow", EVERYONE, VehicleCopy("PinkBow")),
            new Accessory("SurfBoard", "SurfBoard", EVERYONE, Roof("SurfBoard")),
            new Accessory("Halo", "Halo", EVERYONE, Head("Halo")),
            new Accessory("Halo.Vehicle", "Halo", EVERYONE, VehicleCopy("Halo")),
            new Accessory("QuixoteHelmet", "QuixoteHelmet", JOSEFINO, Head("QuixoteHelmet")),
            new Accessory("Flag.Spain", "FlagSpain", EVERYONE, Roof("FlagSpain")),
            new Accessory("Flag.Japan", "FlagJapan", EVERYONE, Roof("FlagJapan")),
            new Accessory("Flag.China", "FlagChina", EVERYONE, Roof("FlagChina")),
            new Accessory("Flag.Russia", "FlagRussia", EVERYONE, Roof("FlagRussia")),
            new Accessory("Flag.Andorra", "FlagAndorra", EVERYONE, Roof("FlagAndorra")),
            new Accessory("Flag.Usa", "FlagUsa", EVERYONE, Roof("FlagUsa")),
            new Accessory("BullHorns", "BullHorns", EVERYONE, Head("BullHorns")),
            new Accessory("BullHorns.Vehicle", "BullHorns", EVERYONE, VehicleCopy("BullHorns")),
            new Accessory("CagaTio", "CagaTio", EVERYONE, Roof("CagaTio")),
        };

        private static readonly (int level, string item)[] REWARD_PLAN =
        {
            (2, "PinkBow"), (3, "Flag.Spain"), (4, "ChickenHat"), (5, SkinSuffix(CHARACTER_SKIN, 1)), (6, "Tricorn"), (6, "Flag.Andorra"),
            (7, "PinkBow.Vehicle"), (8, SkinSuffix(VEHICLE_SKIN, 1)), (9, "SurfBoard"), (10, SkinSuffix(WHEELS_SKIN, 1)),
            (11, "BullHorns"), (11, "Flag.Japan"), (12, "CagaTio"), (13, "SantaHat"), (14, "BullHorns.Vehicle"), (15, "QuixoteHelmet"), (15, "CatEars"),
            (16, "Axe"), (16, "Flag.China"), (17, "Halo"), (18, "CatEars.Vehicle"), (18, "GoldenMustache"), (19, "Halo.Vehicle"),
            (20, SkinSuffix(CHARACTER_SKIN, GOLD_VARIANT)), (21, "Flag.Usa"), (22, "Crown"), (23, "Flag.Russia"), (24, SkinSuffix(VEHICLE_SKIN, GOLD_VARIANT)),
            (25, "GoldenMustache.Vehicle"), (25, CHARACTER_SKIN + ID_SEPARATOR + WHITE_SKIN_SUFFIX), (26, SkinSuffix(WHEELS_SKIN, GOLD_VARIANT)),
        };

        private static Placement Head(string prefab) => new Placement(CHARACTER_HEAD, prefab);

        private static Part[] Flag(Part[] cloth, params Part[] emblems) =>
            new[] { new Part(PrimitiveType.Cylinder, WHITE, new Vector3(0f, FLAG_POLE_HALF_HEIGHT, 0f), new Vector3(0.03f, FLAG_POLE_HALF_HEIGHT, 0.03f)) }
                .Concat(cloth).Concat(emblems).ToArray();

        private static Part[] Stripes(params Swatch[] colors)
        {
            float height = FLAG_SIZE.y / colors.Length;
            return colors.Select((color, i) => new Part(PrimitiveType.Cube, color,
                new Vector3(FLAG_CENTER.x, FLAG_CENTER.y + FLAG_SIZE.y / 2f - height * (i + 0.5f), 0f), new Vector3(FLAG_SIZE.x, height, FLAG_CLOTH_DEPTH))).ToArray();
        }

        private static Part[] Columns(params Swatch[] colors)
        {
            float width = FLAG_SIZE.x / colors.Length;
            return colors.Select((color, i) => new Part(PrimitiveType.Cube, color,
                new Vector3(FLAG_CENTER.x - FLAG_SIZE.x / 2f + width * (i + 0.5f), FLAG_CENTER.y, 0f), new Vector3(width, FLAG_SIZE.y, FLAG_CLOTH_DEPTH))).ToArray();
        }

        private static Part Emblem(PrimitiveType shape, Swatch color, Vector2 offset, Vector3 scale, Vector3 rotation = default) =>
            new Part(shape, color, new Vector3(FLAG_CENTER.x + offset.x, FLAG_CENTER.y + offset.y, 0f), scale, rotation);

        private static Placement Face(string prefab) => new Placement(CHARACTER_FACE, prefab);

        private static Placement Roof(string prefab) => new Placement(VEHICLE_TOP, prefab);

        private static Placement VehicleCopy(string prefab) => new Placement(VEHICLE_TOP, prefab, VEHICLE_COPY_SCALE);

        private static string SkinSuffix(string slotId, int variant) => slotId + ID_SEPARATOR + variant;

        #endregion

        #region Menu

        [MenuItem(MENU + "Run Full Setup")]
        public static void RunFullSetup()
        {
            CreateSlotsAndCatalog();
            ImportLegacySkins();
            SplitCutsceneCarSkins();
            CreateWhiteSkin();
            CreateAccessories();
            RebuildCatalog();
            CreateRewardPlan();
            SetupRigs();
            AssetDatabase.SaveAssets();
            Debug.Log("Customization setup finished.");
        }

        [MenuItem(MENU + "Create Slots And Catalog")]
        public static void CreateSlotsAndCatalog()
        {
            EnsureFolder(SLOTS_FOLDER);
            EnsureFolder(RESOURCES_FOLDER);
            var slots = new List<CustomizationSlot>();
            foreach ((string id, CustomizationCategory category, bool required) in SLOTS)
            {
                CustomizationSlot slot = LoadOrCreate<CustomizationSlot>(SlotPath(id));
                Edit(slot, so =>
                {
                    so.FindProperty("id").stringValue = id;
                    so.FindProperty("displayNameKey").stringValue = SLOT_KEY_PREFIX + id;
                    so.FindProperty("category").enumValueIndex = (int)category;
                    so.FindProperty("required").boolValue = required;
                });
                slots.Add(slot);
            }
            CustomizationCatalog catalog = LoadOrCreate<CustomizationCatalog>(CATALOG_PATH);
            Edit(catalog, so => Fill(so.FindProperty("slots"), slots));
            LoadOrCreate<RewardTable>(REWARDS_PATH);
        }

        [MenuItem(MENU + "Import Legacy Skins")]
        public static void ImportLegacySkins()
        {
            foreach (CharacterData character in Characters())
            {
                string folder = ItemsFolderOf(character);
                for (int variant = 0; variant < LegacySkins.VARIANTS; variant++)
                {
                    foreach ((string slotId, string materialsFolder) in LEGACY_PARTS)
                    {
                        string id = LegacySkins.ItemId(character.CharacterName, slotId, variant);
                        string itemPath = folder + "/" + id + ASSET_EXTENSION;
                        if (AssetDatabase.LoadAssetAtPath<MaterialSkinItem>(itemPath) != null) continue;
                        bool isDefault = variant == LevelConstants.DEFAULT_SKIN_ID;
                        List<(Material, Material)> swaps = isDefault ? new List<(Material, Material)>() : LegacySwaps(character, variant, slotId, materialsFolder);
                        bool isCharacterSkin = slotId == CHARACTER_SKIN;
                        WriteSkin(LoadOrCreate<MaterialSkinItem>(itemPath), id, VARIANT_NAME_KEYS[variant], isDefault, character, slotId, swaps,
                            isCharacterSkin ? CharacterCode.Of(character.CharacterName, variant) : string.Empty,
                            isCharacterSkin ? LegacyIcon(character.CharacterName, variant) : null);
                    }
                }
            }
        }

        [MenuItem(MENU + "Split Cutscene Car Skins")]
        public static void SplitCutsceneCarSkins()
        {
            foreach (CharacterData character in Characters())
                for (int variant = 0; variant < LegacySkins.VARIANTS; variant++)
                {
                    MaterialSkinItem characterSkin = LegacySkin(character, CHARACTER_SKIN, variant);
                    if (characterSkin == null) continue;
                    List<(Material, Material)> kept = SwapsOf(characterSkin);
                    foreach (string partSlot in new[] { VEHICLE_SKIN, WHEELS_SKIN })
                    {
                        MaterialSkinItem part = LegacySkin(character, partSlot, variant);
                        if (part == null) continue;
                        List<(Material, Material)> partSwaps = SwapsOf(part);
                        var partLooks = new HashSet<string>(partSwaps.Where(swap => swap.Item2 != null).Select(swap => swap.Item2.name));
                        List<(Material, Material)> moved = kept.Where(swap => swap.Item2 != null && partLooks.Contains(swap.Item2.name)).ToList();
                        if (moved.Count == 0) continue;
                        foreach ((Material original, Material replacement) in moved) AddSwap(partSwaps, original, replacement);
                        kept = kept.Except(moved).ToList();
                        Edit(part, so => WriteSwaps(so, partSwaps));
                    }
                    Edit(characterSkin, so => WriteSwaps(so, kept));
                }
        }

        [MenuItem(MENU + "Create White Skin")]
        public static void CreateWhiteSkin()
        {
            CharacterData character = Characters().Find(c => c.CharacterName == MARIA_ANTONIA);
            if (character == null) return;
            string folder = SKINS_FOLDER + "/" + character.CharacterName;
            EnsureFolder(folder);
            var swaps = new List<(Material, Material)>();
            foreach ((Material original, Material gold) in LegacySwaps(character, GOLD_VARIANT, CHARACTER_SKIN, LevelConstants.CHARACTER_MATERIALS_FOLDER))
                swaps.Add((original, WhiteCopyOf(gold, folder)));
            string id = character.CharacterName + ID_SEPARATOR + CHARACTER_SKIN + ID_SEPARATOR + WHITE_SKIN_SUFFIX;
            WriteSkin(LoadOrCreate<MaterialSkinItem>(ItemsFolderOf(character) + "/" + id + ASSET_EXTENSION), id, WHITE_SKIN_KEY, false, character, CHARACTER_SKIN, swaps, string.Empty, null);
        }

        [MenuItem(MENU + "Create Accessories")]
        public static void CreateAccessories()
        {
            EnsureFolder(PLACEHOLDERS_FOLDER);
            var prefabs = new Dictionary<string, GameObject>();
            foreach (KeyValuePair<string, Part[]> shape in PLACEHOLDER_SHAPES) prefabs.Add(shape.Key, PlaceholderPrefab(shape.Key, shape.Value));
            foreach (CharacterData character in Characters())
                foreach (Accessory accessory in ACCESSORIES)
                    if (accessory.Owner == EVERYONE || accessory.Owner == character.CharacterName) WriteAccessory(character, accessory, prefabs);
        }

        [MenuItem(MENU + "Rebuild Catalog")]
        public static void RebuildCatalog()
        {
            CustomizationCatalog catalog = AssetDatabase.LoadAssetAtPath<CustomizationCatalog>(CATALOG_PATH);
            if (catalog == null)
            {
                Debug.LogError("No catalog at " + CATALOG_PATH + ". Run Create Slots And Catalog first.");
                return;
            }
            var paths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(UnlockableItem))) paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            paths.Sort(System.StringComparer.Ordinal);
            var items = new List<UnlockableItem>();
            var ids = new HashSet<string>();
            foreach (string path in paths)
            {
                UnlockableItem item = AssetDatabase.LoadAssetAtPath<UnlockableItem>(path);
                if (item == null) continue;
                if (!LoadoutCode.IsValidId(item.Id) || !ids.Add(item.Id))
                {
                    Debug.LogError($"Customization item {path} has an empty, repeated or invalid id ({item.Id}); left out of the catalog.", item);
                    continue;
                }
                items.Add(item);
            }
            Edit(catalog, so => Fill(so.FindProperty("items"), items));
        }

        [MenuItem(MENU + "Create Reward Plan")]
        public static void CreateRewardPlan()
        {
            RewardTable table = LoadOrCreate<RewardTable>(REWARDS_PATH);
            CustomizationCatalog catalog = AssetDatabase.LoadAssetAtPath<CustomizationCatalog>(CATALOG_PATH);
            var rewards = new List<(int, UnlockableItem)>();
            foreach ((int level, string suffix) in REWARD_PLAN)
                foreach (CharacterData character in Characters())
                {
                    UnlockableItem item = catalog.Item(character.CharacterName + ID_SEPARATOR + suffix);
                    if (item != null) rewards.Add((level, item));
                }
            Edit(table, so =>
            {
                SerializedProperty list = so.FindProperty("rewards");
                list.arraySize = rewards.Count;
                for (int i = 0; i < rewards.Count; i++)
                {
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("level").intValue = rewards[i].Item1;
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("item").objectReferenceValue = rewards[i].Item2;
                }
            });
        }

        [MenuItem(MENU + "Setup Rigs")]
        public static void SetupRigs()
        {
            foreach (CharacterData character in Characters())
            {
                SetupPrefab(AssetDatabase.GetAssetPath(character.CarDefaultPrefab), character, true);
                SetupPrefab(MENU_MODELS_FOLDER + "/" + CharacterCode.Of(character.CharacterName, LevelConstants.DEFAULT_SKIN_ID) + PREFAB_EXTENSION, character, true);
                SetupPrefab(AssetDatabase.GetAssetPath(character.WinAnimation), character, false);
                SetupPrefab(AssetDatabase.GetAssetPath(character.LoseAnimation), character, false);
            }
        }

        #endregion

        #region Rigs

        private static void SetupPrefab(string path, CharacterData character, bool isCar)
        {
            if (string.IsNullOrEmpty(path) || AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return;
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (!isCar && root.GetComponent<CustomizationRig>() == null && InheritsRig(path)) return;
                if (isCar && InheritsRig(path)) return;
                CustomizationRig rig = root.GetComponent<CustomizationRig>();
                if (rig == null) rig = root.AddComponent<CustomizationRig>();
                foreach (CustomizationAnchor old in root.GetComponentsInChildren<CustomizationAnchor>(true)) Object.DestroyImmediate(old.gameObject);
                var groups = isCar ? CarGroups(root.transform) : CutsceneGroups(root.transform);
                rig.Configure(character, groups);
                Dictionary<Transform, (Vector3, Quaternion, Vector3, bool)> restPose = isCar ? null : PoseAtFirstFrame(root);
                Transform head = FindHead(isCar ? root.transform.Find(CHARACTER_VISUALS) : root.transform);
                if (head != null)
                {
                    Quaternion facing = Facing(root.transform, head);
                    (Vector3 top, Vector3 face, float width) = HeadPoints(root.transform, head, facing);
                    float headScale = width * root.transform.lossyScale.x / REFERENCE_HEAD_WIDTH;
                    CreateAnchor(facing, head, top, Slot(CHARACTER_HEAD), headScale);
                    CreateAnchor(facing, head, face, Slot(CHARACTER_FACE), headScale);
                }
                else Debug.LogWarning($"No head bone in {path}: head accessories will not show there.");
                if (isCar)
                {
                    Transform chassis = root.transform.Find(CHASSIS_VISUALS);
                    if (chassis != null) CreateAnchor(root.transform.rotation, chassis, TopOf(chassis), Slot(VEHICLE_TOP));
                }
                else CreateCutsceneRoofAnchor(root.transform, character);
                if (restPose != null) Restore(restPose);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Dictionary<Transform, (Vector3, Quaternion, Vector3, bool)> PoseAtFirstFrame(GameObject root)
        {
            var pose = root.GetComponentsInChildren<Transform>(true).ToDictionary(t => t, t => (t.localPosition, t.localRotation, t.localScale, t.gameObject.activeSelf));
            PlayableDirector director = root.GetComponentInChildren<PlayableDirector>(true);
            if (director == null || director.playableAsset == null) return pose;
            director.RebuildGraph();
            director.time = 0;
            director.Evaluate();
            director.Stop();
            return pose;
        }

        private static void Restore(Dictionary<Transform, (Vector3, Quaternion, Vector3, bool)> pose)
        {
            foreach (KeyValuePair<Transform, (Vector3 position, Quaternion rotation, Vector3 scale, bool active)> entry in pose)
            {
                if (entry.Key == null) continue;
                entry.Key.localPosition = entry.Value.position;
                entry.Key.localRotation = entry.Value.rotation;
                entry.Key.localScale = entry.Value.scale;
                entry.Key.gameObject.SetActive(entry.Value.active);
            }
        }

        private static void CreateCutsceneRoofAnchor(Transform root, CharacterData character)
        {
            HashSet<Material> carLooks = OriginalsOf(character, VEHICLE_SKIN);
            HashSet<Material> wheelLooks = OriginalsOf(character, WHEELS_SKIN);
            Renderer car = root.GetComponentsInChildren<Renderer>(true)
                .FirstOrDefault(renderer => (renderer is MeshRenderer || renderer is SkinnedMeshRenderer) && renderer.sharedMaterials.Any(carLooks.Contains)
                    && (renderer.transform.parent != null ? renderer.transform.parent : renderer.transform).GetComponentsInChildren<Renderer>(true)
                        .Any(part => part.sharedMaterials.Any(wheelLooks.Contains)));
            Transform gameplayChassis = character.CarDefaultPrefab != null ? character.CarDefaultPrefab.transform.Find(CHASSIS_VISUALS) : null;
            if (car == null || gameplayChassis == null) return;
            float gameplaySize = gameplayChassis.GetComponentsInChildren<Renderer>(true).Select(MeshSize).DefaultIfEmpty(0f).Max();
            float scale = gameplaySize > 0f ? MeshSize(car) / gameplaySize : 1f;
            CreateAnchor(root.rotation, car.transform, TopOf(car.transform), Slot(VEHICLE_TOP), scale);
        }

        private static HashSet<Material> OriginalsOf(CharacterData character, string slotId)
        {
            var originals = new HashSet<Material>();
            for (int variant = 0; variant < LegacySkins.VARIANTS; variant++)
            {
                MaterialSkinItem skin = LegacySkin(character, slotId, variant);
                if (skin != null) foreach ((Material original, Material _) in SwapsOf(skin)) originals.Add(original);
            }
            return originals;
        }

        private static float MeshSize(Renderer renderer)
        {
            Mesh mesh = renderer is SkinnedMeshRenderer skinned ? skinned.sharedMesh : renderer.GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh == null) return 0f;
            return Vector3.Scale(mesh.bounds.size, renderer.transform.lossyScale).magnitude;
        }

        private static Transform FindHead(Transform root)
        {
            if (root == null) return null;
            foreach (string name in HEAD_BONES)
                foreach (SkinnedMeshRenderer skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    Transform bone = skin.bones.FirstOrDefault(candidate => candidate != null && candidate.name == name);
                    if (bone != null) return bone;
                }
            foreach (string name in HEAD_BONES)
            {
                Transform head = FindDeep(root, name);
                if (head != null) return head;
            }
            return null;
        }

        private static bool InheritsRig(string path)
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(asset);
            return source != null && source.GetComponent<CustomizationRig>() != null;
        }

        private static List<CustomizationRig.SlotRenderers> CarGroups(Transform root) => new List<CustomizationRig.SlotRenderers>
        {
            Group(CHARACTER_SKIN, root.Find(CHARACTER_VISUALS)),
            Group(VEHICLE_SKIN, root.Find(CHASSIS_VISUALS)),
            Group(WHEELS_SKIN, root.Find(WHEELS_VISUALS)),
        };

        private static List<CustomizationRig.SlotRenderers> CutsceneGroups(Transform root) => new List<CustomizationRig.SlotRenderers>
        {
            Group(CHARACTER_SKIN, root), Group(VEHICLE_SKIN, root), Group(WHEELS_SKIN, root),
        };

        private static CustomizationRig.SlotRenderers Group(string slotId, Transform under)
        {
            var renderers = new List<Renderer>();
            if (under != null)
                foreach (Renderer renderer in under.GetComponentsInChildren<Renderer>(true))
                    if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer) renderers.Add(renderer);
            return new CustomizationRig.SlotRenderers { slot = Slot(slotId), renderers = renderers };
        }

        private static void CreateAnchor(Quaternion rotation, Transform parent, Vector3 position, CustomizationSlot slot, float worldScale = 1f)
        {
            var anchor = new GameObject(ANCHOR_PREFIX + slot.Id);
            anchor.transform.SetParent(parent, false);
            anchor.transform.position = position;
            anchor.transform.rotation = rotation;
            Vector3 scale = parent.lossyScale;
            anchor.transform.localScale = new Vector3(Inverse(scale.x), Inverse(scale.y), Inverse(scale.z)) * worldScale;
            anchor.AddComponent<CustomizationAnchor>().Assign(slot);
        }

        private static Vector3 TopOf(Transform part)
        {
            var bounds = new Bounds(part.position, Vector3.zero);
            bool found = false;
            foreach (Renderer renderer in part.GetComponentsInChildren<Renderer>(true))
            {
                if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                if (found) bounds.Encapsulate(renderer.bounds);
                else bounds = renderer.bounds;
                found = true;
            }
            return new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
        }

        private static Quaternion Facing(Transform root, Transform head)
        {
            Transform[] bones = root.GetComponentsInChildren<Transform>(true);
            foreach ((string left, string right) in SHOULDER_BONES)
            {
                Transform leftBone = bones.FirstOrDefault(bone => bone.name == left);
                Transform rightBone = bones.FirstOrDefault(bone => bone.name == right);
                if (leftBone == null || rightBone == null) continue;
                Vector3 forward = Vector3.Cross(Vector3.ProjectOnPlane(rightBone.position - leftBone.position, Vector3.up), Vector3.up);
                if (forward.sqrMagnitude > Mathf.Epsilon) return Quaternion.LookRotation(forward.normalized, Vector3.up);
            }
            return root.rotation;
        }

        private static (Vector3 top, Vector3 face, float width) HeadPoints(Transform root, Transform head, Quaternion facing)
        {
            Matrix4x4 toWorld = Matrix4x4.TRS(root.position, facing, root.lossyScale);
            Matrix4x4 toFrame = toWorld.inverse;
            Vector3 headLocal = toFrame.MultiplyPoint3x4(head.position);
            List<Vector3> points = HeadVertices(root, head).Select(point => toFrame.MultiplyPoint3x4(root.TransformPoint(point))).ToList();
            var bounds = new Bounds(headLocal, Vector3.one * REFERENCE_HEAD_WIDTH);
            if (points.Count > 0)
            {
                bounds = new Bounds(points[0], Vector3.zero);
                foreach (Vector3 point in points) bounds.Encapsulate(point);
            }
            float top = Mathf.Max(bounds.max.y, headLocal.y + MIN_HEAD_HEIGHT);
            float faceHeight = headLocal.y + (top - headLocal.y) * FACE_HEIGHT;
            float front = headLocal.z;
            foreach (Vector3 point in points)
                if (Mathf.Abs(point.x - bounds.center.x) <= FACE_HALF_WIDTH && Mathf.Abs(point.y - faceHeight) <= FACE_BAND) front = Mathf.Max(front, point.z);
            Vector3 topPoint = new Vector3(bounds.center.x, top, bounds.center.z);
            Vector3 facePoint = new Vector3(bounds.center.x, faceHeight, front + FACE_MARGIN);
            return (toWorld.MultiplyPoint3x4(topPoint), toWorld.MultiplyPoint3x4(facePoint), bounds.size.x);
        }

        private static List<Vector3> HeadVertices(Transform root, Transform head)
        {
            var points = new List<Vector3>();
            var baked = new Mesh();
            foreach (SkinnedMeshRenderer skin in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (skin.sharedMesh == null) continue;
                Transform[] bones = skin.bones;
                List<Transform> headRoots = BonesAt(bones, head.position);
                headRoots.Add(head);
                headRoots.AddRange(bones.Where(bone => bone != null && HEAD_DEFORM_BONES.Contains(bone.name)));
                var headBones = new bool[bones.Length];
                bool movesHead = false;
                for (int i = 0; i < bones.Length; i++)
                {
                    headBones[i] = bones[i] != null && headRoots.Exists(bones[i].IsChildOf);
                    movesHead |= headBones[i];
                }
                if (!movesHead) continue;
                skin.BakeMesh(baked, false);
                Vector3[] vertices = baked.vertices;
                BoneWeight[] weights = skin.sharedMesh.boneWeights;
                Matrix4x4 toWorld = Matrix4x4.TRS(skin.transform.position, skin.transform.rotation, Vector3.one);
                for (int v = 0; v < vertices.Length && v < weights.Length; v++)
                    if (HeadWeight(weights[v], headBones) >= HEAD_WEIGHT) points.Add(root.InverseTransformPoint(toWorld.MultiplyPoint3x4(vertices[v])));
            }
            Object.DestroyImmediate(baked);
            return points;
        }

        private static List<Transform> BonesAt(Transform[] bones, Vector3 position)
        {
            var found = new List<Transform>();
            foreach (Transform bone in bones)
                if (bone != null && Vector3.Distance(bone.position, position) <= HEAD_BONE_MATCH_DISTANCE) found.Add(bone);
            return found;
        }

        private static float HeadWeight(BoneWeight weight, bool[] headBones) =>
            WeightOn(headBones, weight.boneIndex0, weight.weight0) + WeightOn(headBones, weight.boneIndex1, weight.weight1) +
            WeightOn(headBones, weight.boneIndex2, weight.weight2) + WeightOn(headBones, weight.boneIndex3, weight.weight3);

        private static float WeightOn(bool[] headBones, int bone, float weight) => bone >= 0 && bone < headBones.Length && headBones[bone] ? weight : 0f;

        private static float Inverse(float value) => Mathf.Approximately(value, 0f) ? 1f : 1f / value;

        private static Transform FindDeep(Transform root, string childName)
        {
            if (root == null) return null;
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == childName) return child;
            return null;
        }

        #endregion

        #region Skins

        private static void WriteSkin(MaterialSkinItem item, string id, string nameKey, bool unlockedByDefault, CharacterData character, string slotId,
            List<(Material, Material)> swaps, string spriteCode, Sprite icon)
        {
            Edit(item, so =>
            {
                so.FindProperty("id").stringValue = id;
                so.FindProperty("displayNameKey").stringValue = nameKey;
                so.FindProperty("unlockedByDefault").boolValue = unlockedByDefault;
                so.FindProperty("character").objectReferenceValue = character;
                so.FindProperty("slot").objectReferenceValue = Slot(slotId);
                so.FindProperty("spriteCode").stringValue = spriteCode;
                so.FindProperty("icon").objectReferenceValue = icon;
                WriteSwaps(so, swaps);
            });
        }

        private static void WriteSwaps(SerializedObject skin, List<(Material, Material)> swaps)
        {
            SerializedProperty list = skin.FindProperty("swaps");
            list.arraySize = swaps.Count;
            for (int i = 0; i < swaps.Count; i++)
            {
                list.GetArrayElementAtIndex(i).FindPropertyRelative("original").objectReferenceValue = swaps[i].Item1;
                list.GetArrayElementAtIndex(i).FindPropertyRelative("replacement").objectReferenceValue = swaps[i].Item2;
            }
        }

        private static List<(Material, Material)> SwapsOf(MaterialSkinItem skin)
        {
            var swaps = new List<(Material, Material)>();
            SerializedProperty list = new SerializedObject(skin).FindProperty("swaps");
            for (int i = 0; i < list.arraySize; i++)
                swaps.Add((list.GetArrayElementAtIndex(i).FindPropertyRelative("original").objectReferenceValue as Material,
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("replacement").objectReferenceValue as Material));
            return swaps;
        }

        private static MaterialSkinItem LegacySkin(CharacterData character, string slotId, int variant) =>
            AssetDatabase.LoadAssetAtPath<MaterialSkinItem>(ItemsFolderOf(character) + "/" + LegacySkins.ItemId(character.CharacterName, slotId, variant) + ASSET_EXTENSION);

        private static List<(Material, Material)> LegacySwaps(CharacterData character, int variant, string slotId, string materialsFolder)
        {
            var swaps = new List<(Material, Material)>();
            Material[] loaded = Resources.LoadAll<Material>(LevelConstants.SKINS_LOADER_PATH + "/" + character.CharacterName + VARIANT_FOLDER_PREFIX + variant + "/" + materialsFolder);
            if (loaded.Length > 0 && character.CarDefaultPrefab != null)
            {
                string under = slotId == CHARACTER_SKIN ? CHARACTER_VISUALS : slotId == VEHICLE_SKIN ? CHASSIS_VISUALS : WHEELS_VISUALS;
                Transform part = character.CarDefaultPrefab.transform.Find(under);
                if (part != null)
                    foreach (Renderer renderer in part.GetComponentsInChildren<Renderer>(true))
                    {
                        if (!(renderer is MeshRenderer || renderer is SkinnedMeshRenderer)) continue;
                        Material[] originals = renderer.sharedMaterials;
                        for (int i = 0; i < originals.Length; i++) AddSwap(swaps, originals[i], loaded[Mathf.Min(i, loaded.Length - 1)]);
                    }
            }
            return swaps;
        }

        private static void AddSwap(List<(Material, Material)> swaps, Material original, Material replacement)
        {
            if (original == null || replacement == null || original == replacement) return;
            foreach ((Material existing, Material _) in swaps)
                if (existing == original) return;
            swaps.Add((original, replacement));
        }

        private static Sprite LegacyIcon(string character, int variant)
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(ICONS_RESOURCE_FOLDER + "/" + CharacterCode.Of(character, variant) + TEXTURE_EXTENSION))
                if (asset is Sprite sprite) return sprite;
            return null;
        }

        private static Material WhiteCopyOf(Material source, string folder)
        {
            string name = source.name + WHITE_SKIN_SUFFIX;
            var material = new Material(source) { name = name };
            if (source.GetTexture(BASE_COLOR_MAP) is Texture texture) material.SetTexture(BASE_COLOR_MAP, WhitenedTexture(texture, folder + "/" + name + TEXTURE_EXTENSION));
            material.SetColor(BASE_COLOR, Color.white);
            material.SetFloat(METALLIC, 0f);
            material.SetFloat(SMOOTHNESS, WHITE_SKIN_SMOOTHNESS);
            string path = folder + "/" + name + MATERIAL_EXTENSION;
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Texture2D WhitenedTexture(Texture source, string path)
        {
            RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(source, target);
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = target;
            var pixels = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            pixels.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            RenderTexture.active = active;
            RenderTexture.ReleaseTemporary(target);
            Color[] colors = pixels.GetPixels();
            for (int i = 0; i < colors.Length; i++)
            {
                float light = Mathf.Lerp(WHITE_SKIN_FLOOR, 1f, colors[i].grayscale);
                colors[i] = new Color(light * WHITE_SKIN_TINT.r, light * WHITE_SKIN_TINT.g, light * WHITE_SKIN_TINT.b, colors[i].a);
            }
            pixels.SetPixels(colors);
            File.WriteAllBytes(path, pixels.EncodeToPNG());
            Object.DestroyImmediate(pixels);
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        #endregion

        #region Accessories

        private static void WriteAccessory(CharacterData character, Accessory accessory, Dictionary<string, GameObject> prefabs)
        {
            string id = character.CharacterName + ID_SEPARATOR + accessory.Id;
            AttachmentItem item = LoadOrCreate<AttachmentItem>(ItemsFolderOf(character) + "/" + id + ASSET_EXTENSION);
            Edit(item, so =>
            {
                so.FindProperty("id").stringValue = id;
                so.FindProperty("displayNameKey").stringValue = accessory.NameKey;
                so.FindProperty("unlockedByDefault").boolValue = accessory.UnlockedByDefault;
                so.FindProperty("character").objectReferenceValue = character;
                SerializedProperty placements = so.FindProperty("placements");
                placements.arraySize = accessory.Placements.Length;
                for (int i = 0; i < accessory.Placements.Length; i++)
                {
                    SerializedProperty placement = placements.GetArrayElementAtIndex(i);
                    if (IsArtistPrefab(placement.FindPropertyRelative("prefab").objectReferenceValue)) continue;
                    Placement planned = accessory.Placements[i];
                    placement.FindPropertyRelative("slot").objectReferenceValue = Slot(planned.SlotId);
                    placement.FindPropertyRelative("prefab").objectReferenceValue = prefabs[planned.Prefab];
                    placement.FindPropertyRelative("position").vector3Value = Vector3.zero;
                    placement.FindPropertyRelative("rotation").vector3Value = Vector3.zero;
                    placement.FindPropertyRelative("scale").vector3Value = Vector3.one * planned.Scale;
                }
            });
        }

        private static bool IsArtistPrefab(Object prefab) => prefab != null && !AssetDatabase.GetAssetPath(prefab).StartsWith(PLACEHOLDERS_FOLDER);

        private static GameObject PlaceholderPrefab(string prefabName, Part[] parts)
        {
            var root = new GameObject(prefabName);
            foreach (Part part in parts)
            {
                GameObject shape = GameObject.CreatePrimitive(part.Shape);
                Object.DestroyImmediate(shape.GetComponent<Collider>());
                shape.transform.SetParent(root.transform, false);
                shape.transform.localPosition = part.Position;
                shape.transform.localRotation = Quaternion.Euler(part.Rotation);
                shape.transform.localScale = part.Scale;
                shape.GetComponent<MeshRenderer>().sharedMaterial = PlaceholderMaterial(part.Swatch);
            }
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PLACEHOLDERS_FOLDER + "/" + prefabName + PREFAB_EXTENSION);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Material PlaceholderMaterial(Swatch swatch)
        {
            string path = PLACEHOLDERS_FOLDER + "/Placeholder" + swatch.Name + MATERIAL_EXTENSION;
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find(LIT_SHADER)) { name = swatch.Name };
            material.SetColor(BASE_COLOR, swatch.Color);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        #endregion

        #region Assets

        private static List<CharacterData> Characters()
        {
            var list = Resources.Load<ListOfCharactersData>(CHARACTERS_RESOURCE);
            var characters = new List<CharacterData>();
            if (list != null)
                foreach (CharacterData character in list.listOfCharactersData)
                    if (character != null) characters.Add(character);
            return characters;
        }

        private static string ItemsFolderOf(CharacterData character)
        {
            string folder = ITEMS_FOLDER + "/" + character.CharacterName;
            EnsureFolder(folder);
            return folder;
        }

        private static string SlotPath(string id) => SLOTS_FOLDER + "/" + id + ASSET_EXTENSION;

        private static CustomizationSlot Slot(string id) => AssetDatabase.LoadAssetAtPath<CustomizationSlot>(SlotPath(id));

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void Edit(Object target, System.Action<SerializedObject> edit)
        {
            var so = new SerializedObject(target);
            edit(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void Fill<T>(SerializedProperty list, List<T> values) where T : Object
        {
            list.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        #endregion
    }
}
