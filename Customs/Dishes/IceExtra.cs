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
    class IceExtra : ModDish
    {
        public override string UniqueNameID => "Strawberry Juice Pitchers";
        public override DishType Type => DishType.Extra;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.None;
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
        public override HashSet<Dish.IngredientUnlock> ExtraOrderUnlocks => new HashSet<Dish.IngredientUnlock> { new Dish.IngredientUnlock { Ingredient = Mod.Ice, MenuItem = Mod.WaterPortion } };
        public override HashSet<Item> MinimumIngredients => new HashSet<Item>
        {
            Mod.Ice
        };

        public override Dictionary<Locale, string> Recipe => new Dictionary<Locale, string>
        {
            { Locale.English, "Fill Pitcher, add Strawberry, and Mix" }
        };
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Strawberry Juice", "Adds Strawberry Juice as a Main", "No Straw only Berry") }
        };
    }
}