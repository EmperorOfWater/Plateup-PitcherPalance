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
namespace KitchenWaterJug.Customs.Dishes
{
    class VegetableLemonadeDish : ModDish
    {
        public override string UniqueNameID => "Vegetable Lemonade Pitchers";
        public override DishType Type => DishType.Main;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.LargeDecrease;
        public override CardType CardType => CardType.Default;
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Large;
        public override UnlockGroup UnlockGroup => UnlockGroup.Dish;
        public override int Difficulty => 4;
        public override bool IsMainThatDoesNotNeedPlates => true;
        //Disable for release
        public override bool IsAvailableAsLobbyOption => false;
        public override List<Unlock> HardcodedRequirements => new List<Unlock> {
        Mod.WaterDish,
        Mod.CarrotJuiceDish,
        Mod.PotatoJuiceDish,
        Mod.OnionJuiceDish
        };
        public override List<Dish.MenuItem> ResultingMenuItems => new List<Dish.MenuItem>
        {
            new Dish.MenuItem
            {
                Item = Mod.CarrotLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.PotatoLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.OnionLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            }
            
        };
        public override HashSet<Item> MinimumIngredients => new HashSet<Item>
        {
            Mod.Water,
            Mod.Jug,
            Mod.Lemon,
            Mod.Sugar,
            Mod.Potato,
            Mod.Onion,
            Mod.Carrot
        };
        public override HashSet<Process> RequiredProcesses => new HashSet<Process>
        {
            Mod.Clean,
            Mod.Cook,
            Mod.Knead,
            Mod.Chop
        };

        public override Dictionary<Locale, string> Recipe => new Dictionary<Locale, string>
        {
            { Locale.English, "Fill Pitcher, Add Chopped Lemon and Sugar to unmixed juice flavour, and Mix" }
        };
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Roots Lemonades", "Adds Carrot, Onion, and Potato Lemonades as Mains", "Rooting and Tooting") }
        };
    }
}