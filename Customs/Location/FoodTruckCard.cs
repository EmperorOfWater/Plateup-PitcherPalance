using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenWaterJug.Registry;

namespace KitchenWaterJug.Customs.Location
{
    internal class FoodTruckCard : ModCard
    {
        public override string UniqueNameID => "FoodTruck Card";
        public override Unlock.RewardLevel ExpReward => Unlock.RewardLevel.Medium;
        public override DishCustomerChange CustomerMultiplier => DishCustomerChange.None;
        public override bool IsUnlockable => false;
        public override UnlockGroup UnlockGroup => UnlockGroup.Special;
        public override CardType CardType => CardType.Setting;
        public override string IconOverride => "<sprite name=\"map\">";
        public override Color ColourOverride => new(0.18f, 0.74f, 0.35f);
        public override IDictionary<Locale, UnlockInfo> LocalisedInfo => new Dictionary<Locale, UnlockInfo>
        {
            { Locale.English, LocalisationUtils.CreateUnlockInfo("Food Truck", "New card each day, Better shop, Shop contains workstations regularly, Start with Leftover bags", "30% More base Customers, Morning & Lunch Rushes") }
        };
        public override List<UnlockEffect> Effects => new List<UnlockEffect>
        {
            new CustomerSpawnEffect {Base = 0.3f},
            new ShopEffect {ExtraShopBlueprints = 3, UpgradedShopChance = 0.2f, AddStaple = (Appliance)GDOUtils.GetExistingGDO(ApplianceReferences.Workstation),ShopCostDecrease= 0.40f},
            new StartBonusEffect {Money=50},
            new StatusEffect { Status= RestaurantStatus.MorningRush},
            new StatusEffect { Status= RestaurantStatus.LunchRush}
        };
    }
}
