using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using KitchenWaterJug;
using KitchenWaterJug.Registry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Entities;
using UnityEngine;

namespace KitchenWaterJug.Customs.Jugs
{
    class LargeJugProvider : ModAppliance
    {
        public override string UniqueNameID => "LargeJugProvider";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("JugProvider");
        public override PriceTier PriceTier => PriceTier.Medium;
        public override bool SellOnlyAsDuplicate => true;
        public override bool IsPurchasable => true;
        public override bool IsAnUpgrade => true;
        public override List<Appliance> Upgrades => new List<Appliance> { Mod.DirtyJugStack };
        public override ShoppingTags ShoppingTags => ShoppingTags.Cooking | ShoppingTags.Misc;
        public override List<(Locale, ApplianceInfo)> InfoList => new()
        {
            ( Locale.English, LocalisationUtils.CreateApplianceInfo("Pitcher Stack", "Provides Pitchers", new List<Appliance.Section>{new Appliance.Section{Title="Massive",Description="Stores 8 Pitchers at once"}}, new() ))
        };
        public override List<Item> RequiresIngredientForShop => new(Mod.Jug.ID);
        public override bool StapleWhenMissing => false;
        public override List<IApplianceProperty> Properties => new List<IApplianceProperty>()
        {
            KitchenPropertiesUtils.GetLimitedCItemProvider(Mod.Jug.ID, 4, 4)
        };

        public override void OnRegister(GameDataObject gameDataObject)
        {

            Material[] mats = new Material[] { MaterialUtils.GetExistingMaterial("Wood 4 - Painted") };

            Prefab.GetChild("Block/Counter2/Counter").ApplyMaterial(mats);
            Prefab.GetChild("Block/Counter2/Counter Doors").ApplyMaterial(mats);
            Prefab.GetChild("Block/Counter2/Glass Pad").ApplyMaterial(MaterialUtils.GetExistingMaterial("Wood 5 - Grey"));

            mats = new Material[] { MaterialUtils.GetExistingMaterial("Wood - Default") };
            Prefab.GetChild("Block/Counter2/Counter Surface").ApplyMaterial(mats);
            Prefab.GetChild("Block/Counter2/Counter Top").ApplyMaterial(mats);


            mats = new Material[] { MaterialUtils.GetExistingMaterial("Knob") };
            Prefab.GetChild("Block/Counter2/Handles").ApplyMaterial(mats);
            LimitedItemSourceView limitedItemSourceView = Prefab.AddComponent<LimitedItemSourceView>();
            FieldInfo _Items = ReflectionUtils.GetField<LimitedItemSourceView>("Items");
            _Items.SetValue(limitedItemSourceView, new List<GameObject>
            {
                Prefab.GetChild("Jug1"),
                Prefab.GetChild("Jug2"),
                Prefab.GetChild("Jug3"),
                Prefab.GetChild("Jug4"),
                Prefab.GetChild("Jug5"),
                Prefab.GetChild("Jug6"),
                Prefab.GetChild("Jug7"),
                Prefab.GetChild("Jug8"),
                Prefab.GetChild("Bug")

            });
        }
    }
}