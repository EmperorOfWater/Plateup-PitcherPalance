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

    public class LemonSugar : CustomItemGroup
    {
        public override string UniqueNameID => "Lemon Sugar";
        public override GameObject Prefab => Mod.Bundle.LoadAsset<GameObject>("LemonSugar").AssignMaterialsByNames();
        public override bool AllowSplitMerging => false;
        public override ItemCategory ItemCategory => ItemCategory.Generic;
        public override ItemStorage ItemStorageFlags => ItemStorage.None;
        public override List<ItemGroup.ItemSet> Sets => new List<ItemGroup.ItemSet>()
        {
            new ItemGroup.ItemSet()
            {
                Max = 2,
                Min = 2,
                Items = new List<Item>()
                {
                    Mod.LemonSlice,
                    Mod.Sugar
                },

            },
            new ItemGroup.ItemSet()
            {
                Max = 1,
                Min = 1,
                Items = new List<Item>()
                {

                    Mod.AppleSlice,
                    Mod.CarrotChopped,
                    Mod.CranberriesChopped,
                    Mod.Cherry,
                    Mod.MandarinSlice,
                    Mod.MandarinSlice2,
                    Mod.MandarinSlice4,
                    Mod.OnionChopped,
                    Mod.PotatoChopped,
                    Mod.PumpkinPieces,
                    Mod.Strawberry
                },

            }
        };
        public override List<ItemGroupView.ColourBlindLabel> Labels => new List<ItemGroupView.ColourBlindLabel>()
        {
          new() {
            Item = Mod.Sugar,
            Text = "S"
          },
          new() {
            Item = Mod.LemonSlice,
            Text = "L"
          },
          new() {
            Item = Mod.CarrotChopped,
            Text = "C"
          },
          new() {
            Item = Mod.CranberriesChopped,
            Text = "Cb"
          },
          new() {
            Item = Mod.Cherry,
            Text = "Ch"
          },
          new() {
            Item = Mod.MandarinSlice,
            Text = "M-"
          },
          new() {
            Item = Mod.MandarinSlice2,
            Text = "M"
          },
          new() {
            Item = Mod.MandarinSlice4,
            Text = "M+"
          },
          new() {
            Item = Mod.OnionChopped,
            Text = "O"
          },
          new() {
            Item = Mod.PotatoChopped,
            Text = "P"
          },
          new() {
            Item = Mod.PumpkinPieces,
            Text = "Pk"
          }
        };

        public override void OnRegister(GameDataObject gameDataObject)
        {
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
                    },
                    new()
                    {
                        Item = Mod.Cherry,
                        GameObject = Prefab.GetChild("Cherries"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.Strawberry,
                        GameObject = Prefab.GetChild("Strawberry"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.CranberriesChopped,
                        GameObject = Prefab.GetChild("Cranberries"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.PumpkinPieces,
                        GameObject = Prefab.GetChild("Pumpkin"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.AppleSlice,
                        GameObject = Prefab.GetChild("Apple"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.MandarinSlice,
                        GameObject = Prefab.GetChild("Mandarin"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.MandarinSlice2,
                        GameObject = Prefab.GetChild("Mandarin2"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.MandarinSlice4,
                        GameObject = Prefab.GetChild("Mandarin4"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.PotatoChopped,
                        GameObject = Prefab.GetChild("Potato"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.OnionChopped,
                        GameObject = Prefab.GetChild("Onion"),
                        DrawAll = true
                    },
                    new()
                    {
                        Item = Mod.CarrotChopped,
                        GameObject = Prefab.GetChild("Carrot"),
                        DrawAll = true
                    }

                };
            }
        }
    }
}