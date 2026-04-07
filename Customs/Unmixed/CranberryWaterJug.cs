using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kitchen;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.Utils;
using Unity.Entities;
using UnityEngine;

namespace KitchenWaterJug.Customs.Unmixed
{

    public class CranberryWaterJug : CustomItemGroup
    {
        public override string UniqueNameID => "Cranberry Water Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("CranberryWaterJug");
        public override bool AllowSplitMerging => false;
        //public override float SplitSpeed => Mod.JugPortionSpeedMultiplyer;
        //public override int SplitCount => Mod.JugSplitCount;
        //public override Item SplitSubItem => Mod.WaterJugPortion;
        //public override List<Item> SplitDepletedItems => new() { Mod.Jug };
        //public override bool PreventExplicitSplit => false;
        public override Item DisposesTo  => Mod.DirtyJug;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override List<ItemGroup.ItemSet> Sets => new List<ItemGroup.ItemSet>()
        {
            new ItemGroup.ItemSet()
            {
                Max = 1,
                Min = 1,
                Items = new List<Item>()
                {
                    Mod.WaterJug
                },
                IsMandatory = true,
            },
            new ItemGroup.ItemSet()
            {
                Max = 1,
                Min = 1,
                Items = new List<Item>()
                {
                    Mod.CranberriesChopped
                }
            }
        };
        public override List<Item.ItemProcess> Processes => new List<Item.ItemProcess>
        {
            Mod.BurnOff,
            new Item.ItemProcess
            {
                Duration = Mod.Mixing.Duration,
                Process = Mod.Mixing.Process,
                IsBad = Mod.Mixing.IsBad,
                Result = Mod.CranberryJuiceJug
            }
        };


        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            Prefab.ApplyMaterialToChild(Mod.JugWaterDefaultName.Replace("§", (Mod.JugSplitCount).ToString()), "Tomato Flesh 2");
        }
    }
}