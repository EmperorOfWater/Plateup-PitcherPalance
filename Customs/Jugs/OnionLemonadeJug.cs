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
    class OnionLemonadeJug : CustomItem
    {
        public override string UniqueNameID => "Onion Lemonade Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("OnionLemonadeJug");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override ItemValue ItemValue => ItemValue.Small;
        public override string ColourBlindTag => "Ol";
        public override float SplitSpeed => Mod.JugPortionSpeedMultiplyer;
        public override int SplitCount => Mod.JugSplitCount;
        public override Item SplitSubItem => Mod.OnionLemonadePortion;
        public override List<Item> SplitDepletedItems => new() { Mod.DirtyJug };
        public override bool PreventExplicitSplit => false;

        public override List<Item.ItemProcess> Processes => new List<Item.ItemProcess>
        {
            Mod.BurnOff
        };
        public override Item DisposesTo => Mod.DirtyJug;

        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            for (int i = 0; i < Mod.JugSplitCount; i++)
            {
                Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (i + 1).ToString()), "Onion - Lemonade");
            }
            if (!Prefab.HasComponent<Mod.JugWaterSplitView>())
            {
                var view = Prefab.AddComponent<Mod.JugWaterSplitView>();
                view.Setup(Prefab);
            }
        }
    }
}