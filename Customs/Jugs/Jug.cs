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
    class Jug : CustomItem
    {
        public override string UniqueNameID => "Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("Jug");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override bool IsIndisposable => true;
        public override Appliance DedicatedProvider => Mod.StarterJugProvider;
        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Glass", Mod.JugGlassTexture);
        }
    }
}