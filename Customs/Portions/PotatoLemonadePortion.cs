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
    class PotatoLemonadePortion : CustomItem
    {
        public override string UniqueNameID => "Potato Lemonade Cup";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("PotatoLemonadePortion");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.StackableFood;
        public override ItemValue ItemValue => ItemValue.Medium;
        public override string ColourBlindTag => "pl";
        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (Mod.JugSplitCount).ToString()), "Raw Potato");
        }
    }
}