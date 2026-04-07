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
namespace KitchenWaterJug.Customs.Portions
{
    class CarrotLemonadePortion : CustomItem
    {
        public override string UniqueNameID => "Carrot Lemonade Cup";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("CarrotLemonadePortion");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.StackableFood;
        public override ItemValue ItemValue => ItemValue.Medium;
        public override string ColourBlindTag => "cl";
 
        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (Mod.JugSplitCount).ToString()), "Carrot - Lemonade");
        }
    }
}