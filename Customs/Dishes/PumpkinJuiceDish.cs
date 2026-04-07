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
    class PumpkinJuiceDish : ModDish
    {
        public override string UniqueNameID => "Pumpkin Juice Pitchers";
        public override DishType Type => DishType.Main;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.SmallDecrease;
        public override CardType CardType => CardType.Default;
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Medium;
        public override UnlockGroup UnlockGroup => UnlockGroup.Dish;
        public override int Difficulty => 1;
        public override bool IsMainThatDoesNotNeedPlates => true;
        //Disable for release
        //public override bool IsAvailableAsLobbyOption => true;
        public override List<Unlock> HardcodedRequirements => new List<Unlock> {
        Mod.WaterDish
        };
        public override List<Dish.MenuItem> ResultingMenuItems => new List<Dish.MenuItem>
        {
            new Dish.MenuItem
            {
                Item = Mod.PumpkinJuicePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            }
        };
        public override HashSet<Item> MinimumIngredients => new HashSet<Item>
        {
            Mod.Water,
            Mod.Jug,
            Mod.Pumpkin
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
            { Locale.English, "Fill Pitcher, add Chopped Pumpkin, and Mix" }
        };
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Pumpkin Juice", "Adds Pumpkin Juice as a Main", "Makes you Jacked") }
        };
    }
}