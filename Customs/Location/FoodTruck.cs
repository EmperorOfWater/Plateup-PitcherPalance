using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UIElements;

namespace KitchenWaterJug.Customs.Location
{
    internal class FoodTruck : CustomRestaurantSetting
    {
        public override string UniqueNameID => "Food Truck";
        public override WeatherMode WeatherMode => WeatherMode.Fireflies;
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("FoodTruckSnowGlobe").AssignMaterialsByNames();
        public override List<(Locale, BasicInfo)> InfoList => Mod.FoodTruckLang;
        public override UnlockPack UnlockPack => Mod.FoodTruckCompositeCardPack;
        public override Unlock StartingUnlock => Mod.FoodTruckCard;
        public override bool AlwaysLight => true;
        public override LayoutProfile ForceLayout => Mod.FoodTruckLayout;
        public override List<IDecorationConfiguration> Decorators => new List<IDecorationConfiguration> {
        new CountrysideDecorator.DecorationsConfiguration
            {
                Scatters = new List<CountrysideDecorator.DecorationsConfiguration.Scatter>
                {
                    new CountrysideDecorator.DecorationsConfiguration.Scatter
                    {
                        Appliance = Mod.Tree,
                        Probability = 0.15f
                    },
                    new CountrysideDecorator.DecorationsConfiguration.Scatter
                    {
                        Appliance = Mod.Cobble,
                        Probability = 0.1f
                    }
                },
                Cobblestone = Mod.Cobble,
                Ground = Mod.FoodTruckGround,
            }
        };
    }
}
