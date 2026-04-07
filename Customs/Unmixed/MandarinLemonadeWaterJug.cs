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

    public class MandarinLemonadeWaterJug : CustomItemGroup
    {
        public override string UniqueNameID => "Mandarin Lemonade Water Pitcher";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("MandarinLemonadeWaterJug");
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
                IsMandatory = true
            },
            new ItemGroup.ItemSet()
            {
                Max = 1,
                Min = 1,
                Items = new List<Item>()
                {
                    Mod.MandarinSlice,
                    Mod.MandarinSlice2,
                    Mod.MandarinSlice4
                },
                IsMandatory = true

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
                IsMandatory = false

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
                Result = Mod.MandarinLemonadeJug
            }
        };


        public override void OnRegister(GameDataObject gameDataObject)
        {
            Prefab.ApplyMaterialToChild("Prefab/Jug/Glass", Mod.JugGlassTexture);
            Prefab.ApplyMaterialToChild("Prefab/Water", "Mandarin Pulp");
            Prefab.ApplyMaterialToChild("Prefab/Lemon", "Mandarin - Lemonade Water");
            Prefab.ApplyMaterialToChild("Prefab/Sugar/Cube", "Metal - Brass");
            Prefab.ApplyMaterialToChild("Prefab/Sugar/Cube.001", "Sugar");
            if (Prefab.TryGetComponent(out ItemGroupView itemGroupView))
            {
                itemGroupView.ComponentGroups = new List<ItemGroupView.ComponentGroup>
                {
                    new()
                    {
                        Item = Mod.LemonSlice,
                        GameObject = Prefab.GetChild("Prefab/Lemon"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.Sugar,
                        GameObject = Prefab.GetChild("Prefab/Sugar"),
                        DrawAll = true
                    }
                };
            }
        }
    }
}