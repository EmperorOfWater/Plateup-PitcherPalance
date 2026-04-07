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
    class SoapyJug : CustomItem
    {
        public override string UniqueNameID => "Soapy Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("SoapyJug");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.StackableFood;
        public override bool IsIndisposable => true;
        public override Appliance DedicatedProvider => Mod.StarterJugProvider;
        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Glass", "Solid Glass");
        }
        public override List<Item.ItemProcess> Processes => new List<Item.ItemProcess>
        {
            new Item.ItemProcess
            {
                Duration = 2,
                Process = Mod.SteepTea,
                IsBad = false,
                Result = Mod.Jug
            }
        };
        public override Item.ItemProcess AutomaticItemProcess => new Item.ItemProcess
        {
            Duration = 2,
            Process = Mod.SteepTea,
            IsBad = false,
            Result = Mod.Jug
        };
    }
}