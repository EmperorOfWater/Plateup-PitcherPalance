using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KitchenWaterJug.Registry;

namespace KitchenWaterJug.Customs.Decor
{
    internal class SnowDark : ModWallpaper
    {
        public override string UniqueNameID => "SnowDark";
        public override Material Material => CustomMaterials.GetCustomMaterial("Wallpaper - Snow - Dark");
    }
}
