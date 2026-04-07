using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenWaterJug.Registry;

namespace KitchenWaterJug.Customs.Decor
{
    internal class BasicBlack : ModWallpaper
    {
        public override string UniqueNameID => "BasicBlack";
        public override Material Material => CustomMaterials.GetCustomMaterial("Basic Wallpaper Black");
    }
}
