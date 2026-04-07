using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen;
using KitchenData;
using KitchenLib.References;
using KitchenLib.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace KitchenWaterJug.Registry
{
    public abstract class ModAppliance : CustomAppliance
    {
        public virtual List<Item> RequiresIngredientForShop { get; protected set; } = new List<Item>();
        public override void Convert(GameData gameData, out GameDataObject gameDataObject)
        {
            Appliance appliance = ScriptableObject.CreateInstance<Appliance>();
            OverrideVariable(appliance, "ID", ID);
            OverrideVariable(appliance, "Prefab", Prefab);
            OverrideVariable(appliance, "HeldAppliancePrefab", HeldAppliancePrefab);
            OverrideVariable(appliance, "EffectRange", EffectRange);
            OverrideVariable(appliance, "EffectCondition", EffectCondition);
            OverrideVariable(appliance, "EffectType", EffectType);
            OverrideVariable(appliance, "IsNonInteractive", IsNonInteractive);
            OverrideVariable(appliance, "Layer", Layer);
            OverrideVariable(appliance, "ForceHighInteractionPriority", ForceHighInteractionPriority);
            OverrideVariable(appliance, "EntryAnimation", EntryAnimation);
            OverrideVariable(appliance, "ExitAnimation", ExitAnimation);
            OverrideVariable(appliance, "SkipRotationAnimation", SkipRotationAnimation);
            OverrideVariable(appliance, "IsPurchasable", IsPurchasable);
            OverrideVariable(appliance, "IsPurchasableAsUpgrade", IsPurchasableAsUpgrade);
            OverrideVariable(appliance, "ThemeRequired", ThemeRequired);
            OverrideVariable(appliance, "ShoppingTags", ShoppingTags);
            OverrideVariable(appliance, "RarityTier", RarityTier);
            OverrideVariable(appliance, "PriceTier", PriceTier);
            OverrideVariable(appliance, "ShopRequirementFilter", ShopRequirementFilter);
            OverrideVariable(appliance, "RequiresIngredientForShop", RequiresIngredientForShop);
            OverrideVariable(appliance, "RequiresPhaseForShop", RequiresPhaseForShop);
            OverrideVariable(appliance, "StapleWhenMissing", StapleWhenMissing);
            OverrideVariable(appliance, "SellOnlyAsDuplicate", SellOnlyAsDuplicate);
            OverrideVariable(appliance, "SellOnlyAsUnique", SellOnlyAsUnique);
            OverrideVariable(appliance, "PreventSale", PreventSale);
            OverrideVariable(appliance, "IsNonCrated", IsNonCrated);
            OverrideVariable(appliance, "Info", Info);
            if (PurchaseCostOverride != -1)
            {
                Mod.LogInfo($"Assigning : {PurchaseCostOverride} >> PurchaseCostOverride");
                ApplianceOverrides.AddPurchaseCostOverride(appliance.ID, PurchaseCostOverride);
            }

            if (InfoList.Count > 0)
            {
                Mod.LogInfo("Setting up localisation");
                SetupLocalisation(InfoList, ref appliance.Info);
            }
            else if (appliance.Info == null)
            {
                Mod.LogInfo("Setting up fallback localisation");
                appliance.Info = new LocalisationObject<ApplianceInfo>();
                if (!appliance.Info.Has(Locale.English))
                {
                    ApplianceInfo applianceInfo = ScriptableObject.CreateInstance<ApplianceInfo>();
                    applianceInfo.Name = Name;
                    applianceInfo.Description = Description;
                    applianceInfo.Sections = Sections;
                    applianceInfo.Tags = Tags;
                    appliance.Info.Add(Locale.English, applianceInfo);
                }
            }

            if (AutoGenerateNavMeshObject && appliance.Prefab != null)
            {
                Mod.LogInfo("Setting up NavMeshObstacle");
                if (appliance.Prefab.GetComponentsInChildren<NavMeshObstacle>().Length == 0)
                {
                    Appliance appliance2 = gameData.Get<Appliance>().FirstOrDefault((Appliance a) => a.ID == ApplianceReferences.Countertop);
                    foreach (Transform componentInChild in appliance2.Prefab.GetComponentInChildren<Transform>())
                    {
                        if (componentInChild.gameObject.HasComponent<NavMeshObstacle>())
                        {
                            GameObjectUtils.CopyComponent(componentInChild.gameObject.GetComponent<NavMeshObstacle>(), appliance.Prefab);
                            break;
                        }
                    }
                }
            }

            gameDataObject = appliance;
        }
    }
}
