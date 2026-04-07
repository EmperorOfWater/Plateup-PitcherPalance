using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Entities;
using Kitchen;
using KitchenMods;
namespace KitchenWaterJug.Systems
{
    internal class ProvidesFoodtruck: GameSystemBase, IModSystem
    {

        private EntityQuery _settingUpgrades;

        protected override void Initialise()
        {
            base.Initialise();
            _settingUpgrades = GetEntityQuery(typeof(CSettingUpgrade));
        }

        protected override void OnUpdate()
        {
            using NativeArray<Entity> settingUpgrades = _settingUpgrades.ToEntityArray(Allocator.TempJob);
            foreach (Entity settingUpgrade in settingUpgrades)
            {
                if (Require(settingUpgrade, out CSettingUpgrade cSettingUpgrade))
                {
                    if (cSettingUpgrade.SettingID == Mod.FoodTruck.ID)
                    {
                        return;
                    }
                } 
            }

            Entity e = EntityManager.CreateEntity(typeof(CSettingUpgrade));
            EntityManager.SetComponentData(e, new CSettingUpgrade
            {
                SettingID = Mod.FoodTruck.ID,

            });
            Mod.FoodTruck.ForceLayout = Mod.FoodTruckLayout;
        }
    }
}