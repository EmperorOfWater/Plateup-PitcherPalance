using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenData;
using KitchenLib.Utils;
using KitchenWaterJug;
using KitchenWaterJug.Registry;
using Unity.Entities;
using KitchenWaterJug.Customs.Jugs;
namespace KitchenWaterJug.Customs.Dishes
{

    class WaterDish : ModDish
    {
        public override string UniqueNameID => "Water Pitchers";
        public override DishType Type => DishType.Main;
        public override GameObject DisplayPrefab => Mod.Bundle.LoadAsset<GameObject>("WaterJugIcon");
        public override GameObject IconPrefab => Mod.Bundle.LoadAsset<GameObject>("WaterJugIcon");
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.LargeIncrease;
        public override CardType CardType => CardType.Default;
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Medium;
        public override UnlockGroup UnlockGroup => UnlockGroup.Dish;
        public override int Difficulty => 1;
        public override float SelectionBias => 0.25f;
        public override bool IsAvailableAsLobbyOption => true;
        public override bool IsMainThatDoesNotNeedPlates => true;
        public override List<string> StartingNameSet => new List<string> { "Water You doing step pitcher", "H₂O", "Stay Hydrated!", "The Waterhole", "<sprite=3>", "Dihydrogen Monoxide!", "We're So Wet!", "Just Add Water", "Pitcher Palace", "Water Mess", "They Hit The Second Pitcher", "The Poolrooms", "Way of the water", "Just Keep Swimming", "<color=#0af>Liquids", "Water World"};
        public override List<Dish.MenuItem> ResultingMenuItems => new List<Dish.MenuItem>
        {
            new Dish.MenuItem
            {
                Item = Mod.WaterPortion,
                Phase = MenuPhase.Main,
                Weight = 1
            }
        };
        public override HashSet<Item> MinimumIngredients => new HashSet<Item>
        {
            Mod.Water,
            Mod.Jug,
        };
        public override HashSet<Process> RequiredProcesses => new HashSet<Process>
        {
            Mod.Clean,
            Mod.Cook
        };

        public override Dictionary<Locale, string> Recipe => new Dictionary<Locale, string>
        {
            { Locale.English, "Add Water to Pitcher" }
        };
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Water", "Adds Water as a Main", "Stay Hydrated!") }
        };
        public override void OnRegister(GameDataObject gameDataObject)
        {
            IconPrefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            IconPrefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (Mod.JugSplitCount).ToString()), "Paper - Postit Blue");
            DisplayPrefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            DisplayPrefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (Mod.JugSplitCount).ToString()), "Paper - Postit Blue");
        }
    }
}