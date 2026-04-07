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

    public class WaterJug : CustomItemGroup
    {
        public override string UniqueNameID => "Water Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("WaterJug");
        public override bool AllowSplitMerging => false;
        public override float SplitSpeed => Mod.JugPortionSpeedMultiplyer;
        public override int SplitCount => Mod.JugSplitCount;
        public override Item SplitSubItem => Mod.WaterPortion;
        public override List<Item> SplitDepletedItems => new() { Mod.DirtyJug };
        public override Item DisposesTo  => Mod.DirtyJug;
        public override bool PreventExplicitSplit => false;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override List<ItemGroupView.ColourBlindLabel> Labels => new List<ItemGroupView.ColourBlindLabel>()
        {
          new ItemGroupView.ColourBlindLabel
          {
            Item = Mod.Water,
            Text = "W"
          }
        };
        public override List<ItemGroup.ItemSet> Sets => new List<ItemGroup.ItemSet>()
        {
            new ItemGroup.ItemSet()
            {
                Max = 2,
                Min = 2,
                Items = new List<Item>()
                {
                    Mod.Water,
                    Mod.Jug
                }
            }
        };
        public override List<Item.ItemProcess> Processes => new List<Item.ItemProcess>
        {
            Mod.BurnOff
        };


        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            for (int i = 0; i < Mod.JugSplitCount; i++)
            {
                Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (i + 1).ToString()), "Paper - Postit Blue");
            }
            if (!Prefab.HasComponent<Mod.JugWaterSplitView>())
            {
                var view = Prefab.AddComponent<Mod.JugWaterSplitView>();
                view.Setup(Prefab);
            }
        }
    }
}