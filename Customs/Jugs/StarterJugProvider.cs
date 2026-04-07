using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using KitchenWaterJug;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Entities;
using UnityEngine;
namespace KitchenWaterJug.Customs.Jugs
{
    class StarterJugProvider : CustomAppliance
    {
        public override string UniqueNameID => "StarterJugProvider";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("StarterJugProvider");
        public override PriceTier PriceTier => PriceTier.Medium;
        public override bool SellOnlyAsDuplicate => true;
        public override bool IsPurchasable => false;
        public override ShoppingTags ShoppingTags => ShoppingTags.Cooking | ShoppingTags.Misc;
        public override List<(Locale, ApplianceInfo)> InfoList => new()
        {
            ( Locale.English, LocalisationUtils.CreateApplianceInfo("Starter Pitcher Stack", "Provides Pitchers", new(), new()) )
        };

        public override List<IApplianceProperty> Properties => new List<IApplianceProperty>()
        {
            KitchenPropertiesUtils.GetLimitedCItemProvider(Mod.Jug.ID, 2, 2)
        };

        public override void OnRegister(GameDataObject gameDataObject)
        {
            Material[] mats = new Material[] { MaterialUtils.GetExistingMaterial("Wood 4 - Painted") };

            Prefab.GetChild("Block/Counter2/Counter").ApplyMaterial(mats);
            Prefab.GetChild("Block/Counter2/Counter Doors").ApplyMaterial(mats);
            Prefab.GetChild("Block/Counter2/Glass Pad").ApplyMaterial(MaterialUtils.GetExistingMaterial("Turkey - Iris"));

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
                Prefab.GetChild("Bug")

            });
        }
    }
}