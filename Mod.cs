global using System.Collections.Generic;
global using System.Reflection;
global using Kitchen;
global using KitchenData;
global using KitchenLib;
global using KitchenLib.Customs;
global using KitchenLib.Event;
global using KitchenLib.References;
global using KitchenLib.Utils;
global using KitchenMods;
global using UnityEngine;
using System.Linq;
using KitchenWaterJug.Customs.Decor;
using KitchenWaterJug.Customs.Dishes;
using KitchenWaterJug.Customs.Jugs;
using KitchenWaterJug.Customs.Location;
using KitchenWaterJug.Customs.Portions;
using KitchenWaterJug.Customs.Unmixed;
// Namespace should have "Kitchen" in the beginning
namespace KitchenWaterJug
{
    public class Mod : BaseMod, IModSystem
    {
        // GUID must be unique and is recommended to be in reverse domain name notation
        // Mod Name is displayed to the player and listed in the mods menu
        // Mod Version must follow semver notation e.g. "1.2.3"
        public const string MOD_GUID = "com.emperor.waterjug";
        public const string MOD_NAME = "Pitcher Parade";
        public const string MOD_VERSION = "0.2.2";
        public const string MOD_AUTHOR = "EmperorOfWater";
        public const string MOD_GAMEVERSION = ">=1.1.4";
        // Game version this mod is designed for in semver
        // e.g. ">=1.1.3" current and all future
        // e.g. ">=1.1.3 <=1.2.3" for all from/until

        // Boolean constant whose value depends on whether you built with DEBUG or RELEASE mode, useful for testing
        public const bool DEBUG_MODE = false;

        public static AssetBundle Bundle;
        //Processes
        internal static Process Cook => GetExistingGDO<Process>(ProcessReferences.Cook);
        internal static Process Clean => GetExistingGDO<Process>(ProcessReferences.Clean);
        internal static Process CleanSoak => GetExistingGDO<Process>(ProcessReferences.CleanSoak);
        internal static Process Knead => GetExistingGDO<Process>(ProcessReferences.Knead);
        internal static Process Chop => GetExistingGDO<Process>(ProcessReferences.Chop);
        internal static Process SteepTea => GetExistingGDO<Process>(ProcessReferences.SteepTea);
        
        //Items
        internal static Item Water => GetExistingGDO<Item>(ItemReferences.Water);
        internal static Item Ice => GetExistingGDO<Item>(ItemReferences.Ice);
        internal static Item Lemon => GetExistingGDO<Item>(ItemReferences.Lemon);
        internal static Item LemonSlice => GetExistingGDO<Item>(ItemReferences.LemonSliced);
        internal static Item Sugar => GetExistingGDO<Item>(ItemReferences.Sugar);
        internal static Item Mandarin => GetExistingGDO<Item>(ItemReferences.MandarinRaw);
        internal static Item MandarinSlice => GetExistingGDO<Item>(ItemReferences.MandarinSlice);
        internal static Item MandarinSlice2 => GetExistingGDO<Item>(ItemReferences.MandarinSlices2Serving);
        internal static Item MandarinSlice4 => GetExistingGDO<Item>(ItemReferences.MandarinSlices4Serving);
        internal static Item Apple => GetExistingGDO<Item>(ItemReferences.Apple);
        internal static Item AppleSlice => GetExistingGDO<Item>(ItemReferences.AppleSlices);
        internal static Item Potato => GetExistingGDO<Item>(ItemReferences.Potato);
        internal static Item PotatoChopped => GetExistingGDO<Item>(ItemReferences.PotatoChopped);
        internal static Item Onion => GetExistingGDO<Item>(ItemReferences.Onion);
        internal static Item OnionChopped => GetExistingGDO<Item>(ItemReferences.OnionChopped);
        internal static Item Carrot => GetExistingGDO<Item>(ItemReferences.Carrot);
        internal static Item CarrotChopped => GetExistingGDO<Item>(ItemReferences.CarrotChopped);
        internal static Item Cranberry => GetExistingGDO<Item>(ItemReferences.Cranberries);
        internal static Item CranberriesChopped => GetExistingGDO<Item>(ItemReferences.CranberriesChopped);
        internal static Item Strawberry => GetExistingGDO<Item>(578808284);
        internal static Item Cherry => GetExistingGDO<Item>(ItemReferences.Cherry);

        internal static Item Pumpkin => GetExistingGDO<Item>(ItemReferences.Pumpkin);

        internal static Item PumpkinPieces => GetExistingGDO<Item>(ItemReferences.PumpkinPieces);
        //Moddeds
        internal static Item Jug => GetModdedGDO<Item, Jug>();

        internal static Item SoapyJug => GetModdedGDO<Item, SoapyJug>();
        internal static Item DirtyJug => GetModdedGDO<Item, DirtyJug>();
        internal static Item LemonSugar => GetModdedGDO<Item, LemonSugar>();
        //Foods
        internal static Item WaterJug => GetModdedGDO<Item, WaterJug>();
        internal static Item WaterPortion => GetModdedGDO<Item, WaterPortion>();

        internal static Item MandarinWaterJug => GetModdedGDO<Item, MandarinWaterJug>();
        internal static Item MandarinJuiceJug => GetModdedGDO<Item, MandarinJuiceJug>();
        internal static Item MandarinJuicePortion => GetModdedGDO<Item, MandarinJuicePortion>();

        internal static Item AppleWaterJug => GetModdedGDO<Item, AppleWaterJug>();
        internal static Item AppleJuiceJug => GetModdedGDO<Item, AppleJuiceJug>();
        internal static Item AppleJuicePortion => GetModdedGDO<Item, AppleJuicePortion>();

        internal static Item CherryWaterJug => GetModdedGDO<Item, CherryWaterJug>();
        internal static Item CherryJuiceJug => GetModdedGDO<Item, CherryJuiceJug>();
        internal static Item CherryJuicePortion => GetModdedGDO<Item, CherryJuicePortion>();

        internal static Item CranberryWaterJug => GetModdedGDO<Item, CranberryWaterJug>();
        internal static Item CranberryJuiceJug => GetModdedGDO<Item, CranberryJuiceJug>();
        internal static Item CranberryJuicePortion => GetModdedGDO<Item, CranberryJuicePortion>();

        internal static Item PumpkinWaterJug => GetModdedGDO<Item, PumpkinWaterJug>();
        internal static Item PumpkinJuiceJug => GetModdedGDO<Item, PumpkinJuiceJug>();
        internal static Item PumpkinJuicePortion => GetModdedGDO<Item, PumpkinJuicePortion>();

        internal static Item StrawberryWaterJug => GetModdedGDO<Item, StrawberryWaterJug>();
        internal static Item StrawberryJuiceJug => GetModdedGDO<Item, StrawberryJuiceJug>();
        internal static Item StrawberryJuicePortion => GetModdedGDO<Item, StrawberryJuicePortion>();
        internal static Item PotatoWaterJug => GetModdedGDO<Item, PotatoWaterJug>();
        internal static Item PotatoJuiceJug => GetModdedGDO<Item, PotatoJuiceJug>();
        internal static Item PotatoJuicePortion => GetModdedGDO<Item, PotatoJuicePortion>();

        internal static Item OnionWaterJug => GetModdedGDO<Item, OnionWaterJug>();
        internal static Item OnionJuiceJug => GetModdedGDO<Item, OnionJuiceJug>();
        internal static Item OnionJuicePortion => GetModdedGDO<Item, OnionJuicePortion>();

        internal static Item CarrotWaterJug => GetModdedGDO<Item, CarrotWaterJug>();
        internal static Item CarrotJuiceJug => GetModdedGDO<Item, CarrotJuiceJug>();
        internal static Item CarrotJuicePortion => GetModdedGDO<Item, CarrotJuicePortion>();

        internal static Item LemonWaterJug => GetModdedGDO<Item, LemonWaterJug>();
        internal static Item LemonadeJug => GetModdedGDO<Item, LemonadeJug>();
        internal static Item LemonadePortion => GetModdedGDO<Item, LemonadePortion>();

        internal static Item CherryLemonadeWaterJug => GetModdedGDO<Item, CherryLemonadeWaterJug>();
        internal static Item CherryLemonadeJug => GetModdedGDO<Item, CherryLemonadeJug>();
        internal static Item CherryLemonadePortion => GetModdedGDO<Item, CherryLemonadePortion>();

        internal static Item CranberryLemonadeWaterJug => GetModdedGDO<Item, CranberryLemonadeWaterJug>();
        internal static Item CranberryLemonadeJug => GetModdedGDO<Item, CranberryLemonadeJug>();
        internal static Item CranberryLemonadePortion => GetModdedGDO<Item, CranberryLemonadePortion>();

        internal static Item StrawberryLemonadeWaterJug => GetModdedGDO<Item, StrawberryLemonadeWaterJug>();
        internal static Item StrawberryLemonadeJug => GetModdedGDO<Item, StrawberryLemonadeJug>();
        internal static Item StrawberryLemonadePortion => GetModdedGDO<Item, StrawberryLemonadePortion>();

        internal static Item CarrotLemonadeWaterJug => GetModdedGDO<Item, CarrotLemonadeWaterJug>();
        internal static Item CarrotLemonadeJug => GetModdedGDO<Item, CarrotLemonadeJug>();
        internal static Item CarrotLemonadePortion => GetModdedGDO<Item, CarrotLemonadePortion>();

        internal static Item OnionLemonadeWaterJug => GetModdedGDO<Item, OnionLemonadeWaterJug>();
        internal static Item OnionLemonadeJug => GetModdedGDO<Item, OnionLemonadeJug>();
        internal static Item OnionLemonadePortion => GetModdedGDO<Item, OnionLemonadePortion>();

        internal static Item PotatoLemonadeWaterJug => GetModdedGDO<Item, PotatoLemonadeWaterJug>();
        internal static Item PotatoLemonadeJug => GetModdedGDO<Item, PotatoLemonadeJug>();
        internal static Item PotatoLemonadePortion => GetModdedGDO<Item, PotatoLemonadePortion>();

        internal static Item AppleLemonadeWaterJug => GetModdedGDO<Item, AppleLemonadeWaterJug>();
        internal static Item AppleLemonadeJug => GetModdedGDO<Item, AppleLemonadeJug>();
        internal static Item AppleLemonadePortion => GetModdedGDO<Item, AppleLemonadePortion>();

        internal static Item MandarinLemonadeWaterJug => GetModdedGDO<Item, MandarinLemonadeWaterJug>();
        internal static Item MandarinLemonadeJug => GetModdedGDO<Item, MandarinLemonadeJug>();
        internal static Item MandarinLemonadePortion => GetModdedGDO<Item, MandarinLemonadePortion>();

        internal static Item PumpkinLemonadeWaterJug => GetModdedGDO<Item, PumpkinLemonadeWaterJug>();
        internal static Item PumpkinLemonadeJug => GetModdedGDO<Item, PumpkinLemonadeJug>();
        internal static Item PumpkinLemonadePortion => GetModdedGDO<Item, PumpkinLemonadePortion>();

        //Modded Providers
        internal static Appliance StarterJugProvider => GetModdedGDO<Appliance, StarterJugProvider>();
        internal static Appliance JugProvider => GetModdedGDO<Appliance, JugProvider>();
        internal static Appliance LargeJugProvider => GetModdedGDO<Appliance, LargeJugProvider>();
        internal static Appliance DirtyJugStack => GetModdedGDO<Appliance, DirtyJugStack>();
        //Decorations & Themes
        public static RestaurantSetting FoodTruck => (RestaurantSetting)GDOUtils.GetCustomGameDataObject<FoodTruck>().GameDataObject;
        public static UnlockCard FoodTruckCard => (UnlockCard)GDOUtils.GetCustomGameDataObject<FoodTruckCard>().GameDataObject;
        public static UnlockPack FoodTruckCardPack => (UnlockPack)GDOUtils.GetCustomGameDataObject<FoodTruckCardPack>().GameDataObject;
        public static CompositeUnlockPack FoodTruckCompositeCardPack => (CompositeUnlockPack)GDOUtils.GetCustomGameDataObject<FoodTruckCompositeCardPack>().GameDataObject;

        public static LayoutProfile FoodTruckLayout => (LayoutProfile)GDOUtils.GetCustomGameDataObject<FoodTrucklayout>().GameDataObject;
        public static List<(Locale, BasicInfo)> FoodTruckLang => new List<(Locale, BasicInfo)>
            {
                (Locale.Default, new BasicInfo { Name = "Food Truck" }),
                (Locale.English, new BasicInfo { Name = "Food Truck"})
            };
        internal static Appliance FoodTruckGround => GetExistingGDO<Appliance>(ApplianceReferences.CountrysideGround);
        internal static Appliance Tree => GetExistingGDO<Appliance>(ApplianceReferences.TreeLake);
        internal static Appliance Cobble => GetExistingGDO<Appliance>(ApplianceReferences.Cobblestone);
        internal static Appliance FlooringApplicator => GetExistingGDO<Appliance>(ApplianceReferences.FlooringApplicator);
        internal static Appliance WallpaperApplicator => GetExistingGDO<Appliance>(ApplianceReferences.WallpaperApplicator);
        //internal static RestaurantSetting => GetModdedGDO<RestaurantSetting, FoodTruck>();
        // Dishes
        internal static Dish WaterDish => GetModdedGDO<Dish, WaterDish>();
        internal static Dish LemonadeDish => GetModdedGDO<Dish, LemonadeDish>();
        internal static Dish MandarinJuiceDish => GetModdedGDO<Dish, MandarinJuiceDish>();
        internal static Dish AppleJuiceDish => GetModdedGDO<Dish, AppleJuiceDish>();
        internal static Dish CherryJuiceDish => GetModdedGDO<Dish, CherryJuiceDish>();
        internal static Dish CranberryJuiceDish => GetModdedGDO<Dish, CranberryJuiceDish>();
        internal static Dish StrawberryJuiceDish => GetModdedGDO<Dish, StrawberryJuiceDish>();
        internal static Dish PumpkinJuiceDish => GetModdedGDO<Dish, PumpkinJuiceDish>();
        internal static Dish PotatoJuiceDish => GetModdedGDO<Dish, PotatoJuiceDish>();
        internal static Dish CarrotJuiceDish => GetModdedGDO<Dish, CarrotJuiceDish>();
        internal static Dish OnionJuiceDish => GetModdedGDO<Dish, OnionJuiceDish>();
        internal static Dish BerryLemonadeDish => GetModdedGDO<Dish, BerryLemonadeDish>();
        internal static Dish FruitLemonadeDish => GetModdedGDO<Dish, FruitLemonadeDish>();
        internal static Dish RootLemonadeDish => GetModdedGDO<Dish, VegetableLemonadeDish>();
        public Mod() : base(MOD_GUID, MOD_NAME, MOD_AUTHOR, MOD_VERSION, MOD_GAMEVERSION, Assembly.GetExecutingAssembly()) { }
        //Predefined ProcessesA
        internal static Item.ItemProcess BurnOff => new Item.ItemProcess
        {
            Duration = 3,
            Process = Mod.Cook,
            IsBad = false,
            Result = Mod.Jug
        };
        internal static Item.ItemProcess Mixing => new Item.ItemProcess
        {
            Duration = 2.75f,
            Process = Mod.Knead,
            IsBad = false
        };
        internal static int JugSplitCount = 4;
        internal static float JugPortionSpeedMultiplyer = 1.25f;
        internal static string JugWaterDefaultName = "Jug/Water§";
        internal static string JugGlassTexture = "Milk Glass";
        protected override void OnInitialise()
        {
            LogWarning($"{MOD_GUID} v{MOD_VERSION} in use!");
        }
        private void AddGameData()
        {
            AddGameDataObject<BlueSlates>();
            AddGameDataObject<SnowDark>();
            AddGameDataObject<BasicBlack>();

            AddGameDataObject<FoodTruck>();
            AddGameDataObject<FoodTrucklayout>();

            AddGameDataObject<FoodTruckCard>();
            AddGameDataObject<FoodTruckCardPack>();
            AddGameDataObject<FoodTruckCompositeCardPack>();

            AddGameDataObject<StarterJugProvider>();
            AddGameDataObject<JugProvider>();
            AddGameDataObject<LargeJugProvider>();
            AddGameDataObject<DirtyJugStack>();

            AddGameDataObject<Jug>();
            AddGameDataObject<SoapyJug>();
            AddGameDataObject<DirtyJug>();
            
            AddGameDataObject<WaterJug>();
            AddGameDataObject<WaterPortion>();

            AddGameDataObject<LemonSugar>();
            AddGameDataObject<LemonWaterJug>();
            AddGameDataObject<LemonadeJug>();
            AddGameDataObject<LemonadePortion>();

            AddGameDataObject<MandarinWaterJug>();
            AddGameDataObject<MandarinJuiceJug>();
            AddGameDataObject<MandarinJuicePortion>();

            AddGameDataObject<AppleWaterJug>();
            AddGameDataObject<AppleJuiceJug>();
            AddGameDataObject<AppleJuicePortion>();

            AddGameDataObject<CherryWaterJug>();
            AddGameDataObject<CherryJuiceJug>();
            AddGameDataObject<CherryJuicePortion>();

            AddGameDataObject<CranberryWaterJug>();
            AddGameDataObject<CranberryJuiceJug>();
            AddGameDataObject<CranberryJuicePortion>();

            AddGameDataObject<StrawberryWaterJug>();
            AddGameDataObject<StrawberryJuiceJug>();
            AddGameDataObject<StrawberryJuicePortion>();

            AddGameDataObject<PumpkinWaterJug>();
            AddGameDataObject<PumpkinJuiceJug>();
            AddGameDataObject<PumpkinJuicePortion>();

            AddGameDataObject<PotatoWaterJug>();
            AddGameDataObject<PotatoJuiceJug>();
            AddGameDataObject<PotatoJuicePortion>();

            AddGameDataObject<CarrotWaterJug>();
            AddGameDataObject<CarrotJuiceJug>();
            AddGameDataObject<CarrotJuicePortion>();

            AddGameDataObject<OnionWaterJug>();
            AddGameDataObject<OnionJuiceJug>();
            AddGameDataObject<OnionJuicePortion>();

            AddGameDataObject<CherryLemonadeWaterJug>();
            AddGameDataObject<CherryLemonadeJug>();
            AddGameDataObject<CherryLemonadePortion>();

            AddGameDataObject<CranberryLemonadeWaterJug>();
            AddGameDataObject<CranberryLemonadeJug>();
            AddGameDataObject<CranberryLemonadePortion>();

            AddGameDataObject<StrawberryLemonadeWaterJug>();
            AddGameDataObject<StrawberryLemonadeJug>();
            AddGameDataObject<StrawberryLemonadePortion>();

            AddGameDataObject<AppleLemonadeWaterJug>();
            AddGameDataObject<AppleLemonadeJug>();
            AddGameDataObject<AppleLemonadePortion>();

            AddGameDataObject<CarrotLemonadeWaterJug>();
            AddGameDataObject<CarrotLemonadeJug>();
            AddGameDataObject<CarrotLemonadePortion>();

            AddGameDataObject<MandarinLemonadeWaterJug>();
            AddGameDataObject<MandarinLemonadeJug>();
            AddGameDataObject<MandarinLemonadePortion>();

            AddGameDataObject<OnionLemonadeWaterJug>();
            AddGameDataObject<OnionLemonadeJug>();
            AddGameDataObject<OnionLemonadePortion>();

            AddGameDataObject<PotatoLemonadeWaterJug>();
            AddGameDataObject<PotatoLemonadeJug>();
            AddGameDataObject<PotatoLemonadePortion>();

            AddGameDataObject<PumpkinLemonadeWaterJug>();
            AddGameDataObject<PumpkinLemonadeJug>();
            AddGameDataObject<PumpkinLemonadePortion>();

            AddGameDataObject<WaterDish>();

            AddGameDataObject<MandarinJuiceDish>();

            AddGameDataObject<AppleJuiceDish>();
            AddGameDataObject<CarrotJuiceDish>();
            AddGameDataObject<CherryJuiceDish>();
            AddGameDataObject<CranberryJuiceDish>();
            AddGameDataObject<OnionJuiceDish>();
            AddGameDataObject<PotatoJuiceDish>();
            AddGameDataObject<PumpkinJuiceDish>();
            AddGameDataObject<StrawberryJuiceDish>();

            AddGameDataObject<LemonadeDish>();
            AddGameDataObject<BerryLemonadeDish>();
            AddGameDataObject<FruitLemonadeDish>();
            AddGameDataObject<VegetableLemonadeDish>();

            LogInfo("Done loading game data.");
        }

        protected override void OnUpdate()
        {
        }

        protected override void OnPostActivate(KitchenMods.Mod mod)
        {
            LogIntro(
                "         █████ ██           █████  █  ████           █      █ ███ █      █████    ██        █████ ██        █████ ███" +
            "\r\n      ██████  ████       ██████  █   █  █████████████     █  ████  █  ██████  █  ████ █  ██████  ████ █  ██████  █ ██    " +
            "\r\n     ██   █  █  ███     ██   █  █   █     █████████      █  █  ████  ██   █  █   █████  ██   █  █ ████  ██   █  █  ██    " +
            "\r\n    █    █  █    ███   █    █  █    █     █  █          █  ██   ██  █    █  █    █ █   █    █  █   ██  █    █  █   ██    " +
            "\r\n        █  █      ██       █  █      ██  █  ██         █  ███           █  █     █         █  █            █  █    █     " +
            "\r\n       ██ ██      ██      ██ ██         █  ███        ██   ██          ██ ██     █        ██ ██           ██ ██   █      " +
            "\r\n       ██ ██      ██      ██ ██        ██   ██        ██   ██          ██ ██     █        ██ ██           ██ ██  █       " +
            "\r\n     ████ ██      █     ████ ██        ██   ██        ██   ██          ██ ████████        ██ ██████       ██ ████        " +
            "\r\n    █ ███ ██     █     █ ███ ██        ██   ██        ██   ██          ██ ██     █        ██ █████        ██ ██  ███     " +
            "\r\n       ██ ███████         ██ ██        ██   ██        ██   ██          ██ ██     ██       ██ ██           ██ ██    ██    " +
            "\r\n       ██ ██████     ██   ██ ██         ██  ██         ██  ██          ██ ██     ██       █  ██           ██ ██    ██    " +
            "\r\n       ██ ██        ███   █  █           ██ █      █    ██ █      █    ██ ██      ██         █            ██ ██    ██    " +
            "\r\n       ██ ██         ███    █             ███     █      ███     █     ██ ██      ██     ████         █   ██ ██    ███   " +
            "\r\n       ██ ██          ██████               ███████        ███████      ██ █        ██      ███████████    ██ █     ██    " +
            "\r\n       ██ █             ███                  ███            ███        █                     ██████       █        █     " +
            "\r\n       █                                                                                                                 "
            );

            LogInfo("Attempting to load ~Pitcher Palace~ bundle...");
            Bundle = mod.GetPacks<AssetBundleModPack>().SelectMany(e => e.AssetBundles).First();
            LogInfo("Done loading ~Pitcher Palace~ bundle.");

            // Register custom GDOs
            AddGameData();
            // Perform actions when game data is built
            Events.BuildGameDataEvent += delegate (object s, BuildGameDataEventArgs args)
            {
            };
        }
        public class JugWaterSplitView : ObjectsSplittableView
        {
            internal void Setup(GameObject prefab)
            {
                var fObjects = ReflectionUtils.GetField<ObjectsSplittableView>("Objects");
                fObjects.SetValue(this, new List<GameObject>()
            {
                prefab.GetChild("Jug/Water1"),
                prefab.GetChild("Jug/Water2"),
                prefab.GetChild("Jug/Water3"),
                prefab.GetChild("Jug/Water4")
            });
            }
        }
        private static T1 GetModdedGDO<T1, T2>() where T1 : GameDataObject
        {
            return (T1)GDOUtils.GetCustomGameDataObject<T2>().GameDataObject;
        }
        private static T GetExistingGDO<T>(int id) where T : GameDataObject
        {
            return (T)GDOUtils.GetExistingGDO(id);
        }
        internal static T Find<T>(int id) where T : GameDataObject
        {
            return (T)GDOUtils.GetExistingGDO(id) ?? (T)GDOUtils.GetCustomGameDataObject(id)?.GameDataObject;
        }

        internal static T Find<T, C>() where T : GameDataObject where C : CustomGameDataObject
        {
            return GDOUtils.GetCastedGDO<T, C>();
        }

        internal static T Find<T>(string modName, string name) where T : GameDataObject
        {
            return GDOUtils.GetCastedGDO<T>(modName, name);
        }
        public static Material[] GetMaterialArray(params string[] materials)
        {
            List<Material> materialList = new List<Material>();
            foreach (string matName in materials)
            {
                string formatted = $"IngredientLib - \"{matName}\"";
                bool flag = CustomMaterials.CustomMaterialsIndex.ContainsKey(formatted);
                if (flag)
                {
                    materialList.Add(CustomMaterials.CustomMaterialsIndex[formatted]);
                }
                else
                {
                    materialList.Add(MaterialUtils.GetExistingMaterial(matName));
                }
            }
            return materialList.ToArray();
        }
        #region Logging
        public static void LogInfo(string _log) { Debug.Log($"[{MOD_NAME}] " + _log); }
        public static void LogIntro(string _log) { Debug.Log($"[Intializing]\n\r" + _log); }
        public static void LogWarning(string _log) { Debug.LogWarning($"[{MOD_NAME}] " + _log); }
        public static void LogError(string _log) { Debug.LogError($"[{MOD_NAME}] " + _log); }
        public static void LogInfo(object _log) { LogInfo(_log.ToString()); }
        public static void LogWarning(object _log) { LogWarning(_log.ToString()); }
        public static void LogError(object _log) { LogError(_log.ToString()); }
        #endregion
    }
}
