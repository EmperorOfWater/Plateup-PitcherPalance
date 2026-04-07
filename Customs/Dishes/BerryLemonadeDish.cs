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
    class BerryLemonadeDish : ModDish
    {
        public override string UniqueNameID => "Berry Lemonade Pitchers";
        public override DishType Type => DishType.Main;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.LargeDecrease;
        public override CardType CardType => CardType.Default;
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Large;
        public override UnlockGroup UnlockGroup => UnlockGroup.Dish;
        public override int Difficulty => 3;
        public override bool IsMainThatDoesNotNeedPlates => true;
        //Disable for release
        public override bool IsAvailableAsLobbyOption => false;
        public override List<Unlock> HardcodedRequirements => new List<Unlock> {
        Mod.WaterDish,
        Mod.CherryJuiceDish,
        Mod.StrawberryJuiceDish,
        Mod.CranberryJuiceDish
        };
        public override List<Dish.MenuItem> ResultingMenuItems => new List<Dish.MenuItem>
        {
            new Dish.MenuItem
            {
                Item = Mod.StrawberryLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.CranberryLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.CherryLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            }
        };
        public override HashSet<Item> MinimumIngredients => new HashSet<Item>
        {
            Mod.Water,
            Mod.Jug,
            Mod.Strawberry,
            Mod.Lemon,
            Mod.Cherry,
            Mod.Cranberry,
            Mod.Sugar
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
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Berry Lemonades", "Adds Cherry, Cranberry, and Strawberry Lemonades as Mains", "It's berry delicious") }
        };
    }
}