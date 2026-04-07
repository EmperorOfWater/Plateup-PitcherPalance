using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

    public class LemonWaterJug : CustomItemGroup
    {
        public override string UniqueNameID => "Lemon Water Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("LemonWaterJug");
        public override bool AllowSplitMerging => false;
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
                Max = 2,
                Min = 2,
                Items = new List<Item>()
                {
                    Mod.LemonSlice,
                    Mod.Sugar
                },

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
                Result = Mod.LemonadeJug
            }
        };


        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Jug/Glass", Mod.JugGlassTexture);
            Prefab.ApplyMaterialToChild("Water", "Paper - Postit Blue");
            Prefab.ApplyMaterialToChild("Lemon", "Lemon - White");
            Prefab.ApplyMaterialToChild("Sugar/Cube", "Metal - Brass");
            Prefab.ApplyMaterialToChild("Sugar/Cube.001", "Sugar");
            if (Prefab.TryGetComponent(out ItemGroupView itemGroupView))
            {
                itemGroupView.ComponentGroups = new List<ItemGroupView.ComponentGroup>
                {
                    new()
                    {
                        Item = Mod.Sugar,
                        GameObject = Prefab.GetChild("Sugar"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.LemonSlice,
                        GameObject = Prefab.GetChild("Lemon"),
                        DrawAll = true
                    }
                    
                };
            }
        }
    }
}