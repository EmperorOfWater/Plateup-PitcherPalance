using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using KitchenData;
using KitchenLib.Customs;
namespace KitchenWaterJug.Customs.Location
{
    internal class FoodTruckCompositeCardPack : CustomCompositeUnlockPack
        {
        public override string UniqueNameID => "FoodTruckPack";
        public override List<UnlockPack> Packs => new List<UnlockPack>
        {
            (UnlockPack)GDOUtils.GetExistingGDO(UnlockPackReferences.FranchiseCardsPack),
            (UnlockPack)GDOUtils.GetExistingGDO(UnlockPackReferences.ThemeCardsPack),
            Mod.FoodTruckCardPack
        };
    }
}
