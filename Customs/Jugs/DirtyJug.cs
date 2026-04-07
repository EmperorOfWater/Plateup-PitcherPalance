using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using KitchenWaterJug;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
namespace KitchenWaterJug.Customs.Jugs
{
    class DirtyJug : CustomItem
    {
        public override string UniqueNameID => "Dirty Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("DirtyJug");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;

        public override bool IsIndisposable => true;
        public override Appliance DedicatedProvider => Mod.JugProvider;

        public override List<Item.ItemProcess> Processes => new List<Item.ItemProcess>
        {
            new Item.ItemProcess
            {
                Duration = 1.4f,
                Process = Mod.Clean,
                IsBad = false,
                Result = Mod.SoapyJug
            },
            new Item.ItemProcess
            {
                Duration = 2.2f,
                Process = Mod.CleanSoak,
                IsBad = false,
                Result = Mod.SoapyJug
            }
        };

        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Glass", "Plate - Dirty Food");
        }
    }
}