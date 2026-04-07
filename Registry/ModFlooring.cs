using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KitchenWaterJug.Registry
{
    public abstract class ModFlooring : CustomDecor
    {
        public override LayoutMaterialType Type => LayoutMaterialType.Floor;
        public override bool IsAvailable => true;
        public override Appliance ApplicatorAppliance => Mod.FlooringApplicator;
    }
}
