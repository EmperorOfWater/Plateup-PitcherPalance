using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenWaterJug.Registry;

namespace KitchenWaterJug.Customs.Decor
{
    internal class BlueSlates : ModFlooring
    {
        public override string UniqueNameID => "BlueSlates";
        public override Material Material => CustomMaterials.GetCustomMaterial("Floor - Slates - Blue");
    }
}
