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
    class CranberryLemonadeJug : CustomItem
    {
        public override string UniqueNameID => "Cranberry Lemonade Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("CranberryLemonadeJug");
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override ItemValue ItemValue => ItemValue.Small;
        public override string ColourBlindTag => "Cbl";
        public override float SplitSpeed => Mod.JugPortionSpeedMultiplyer;
        public override int SplitCount => Mod.JugSplitCount;
        public override Item SplitSubItem => Mod.CranberryLemonadePortion;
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
                Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (i + 1).ToString()), "Cranberry - Lemonade");
            }
            if (!Prefab.HasComponent<Mod.JugWaterSplitView>())
            {
                var view = Prefab.AddComponent<Mod.JugWaterSplitView>();
                view.Setup(Prefab);
            }
        }
    }
}