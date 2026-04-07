using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KitchenWaterJug.Customs.Location
{
    internal class FoodTruckCardPack : CustomModularUnlockPack
    {
        public override string UniqueNameID => "FoodTruckCardPack";
        public override List<IUnlockSet> Sets => new List<IUnlockSet>
        {
            new UnlockSetAutomatic()
        };
        public override List<IUnlockFilter> Filter => new List<IUnlockFilter>
        {
            new FilterBasic()
        };

        public override List<IUnlockSorter> Sorters => new List<IUnlockSorter>
        {
            new UnlockSorterShuffle(),
            new UnlockSorterPriority
            {
                PriorityProbability = 0.75f,
                Groups = new List<UnlockGroup>
                {
                    UnlockGroup.Special
                },
                DishTypes = new List<DishType>
                {
                    DishType.Main,
                    DishType.Side,
                    DishType.Dessert,
                    DishType.Starter,
                    DishType.Extra,
                    DishType.Base
                }
            }
        };

        public override List<ConditionalOptions> ConditionalOptions => new List<ConditionalOptions>
        {
            new ConditionalOptions
            {
                Selector = new UnlockSelectorGroupChoice
                {
                    Group1 = UnlockGroup.Dish,
                    Group2 = UnlockGroup.Dish
                },
                Condition = new UnlockConditionRegular
                {
                    DayInterval = 1,
                    DayOffset = 0,
                    DayMin = 1,
                    DayMax = -1,
                    TierRequired = -1
                }
            }
        };
    }
}
