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
    class FruitLemonadeDish : ModDish
    {
        public override string UniqueNameID => "Fruit Lemonade Pitchers";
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
        Mod.PumpkinJuiceDish,
        Mod.MandarinJuiceDish,
        Mod.AppleJuiceDish
        };
        public override List<Dish.MenuItem> ResultingMenuItems => new List<Dish.MenuItem>
        {
            new Dish.MenuItem
            {
                Item = Mod.AppleLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.MandarinLemonadePortion,
                Phase = MenuPhase.Main,
                Weight = 1
            },
            new Dish.MenuItem
            {
                Item = Mod.PumpkinLemonadePortion,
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
            Mod.Apple,
            Mod.Mandarin,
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
            { Locale.English, "Fill Pitcher, Add Chopped Lemon and Sugar to unmixed juice flavour, and Mix" }
        };
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Berry Lemonades", "Adds Apple, Mandarin, and Pumpkin Lemonades as Mains", "I like em ⋆｡°✩ <i>Fruity</i> ✩°｡⋆") }
        };
    }
}