using System.Collections.Generic;
using Kitchen.Layouts;
using Kitchen.Layouts.Modules;
using KitchenData;
using KitchenLib.Customs;
using KitchenLib.References;
using KitchenLib.Utils;
using KitchenWaterJug.Customs.Location;
using UnityEngine;

namespace KitchenWaterJug.Customs.Location
{
    public class FoodTrucklayout : CustomLayoutProfile
    {
        public override string UniqueNameID => "FoodTrucklayout";
        public override LayoutGraph Graph => GenerateLayout(UniqueNameID);
        public override int MaximumTables => 2;
        public override List<GameDataObject> RequiredAppliances => new List<GameDataObject> {

            GDOUtils.GetExistingGDO(ApplianceReferences.Workstation),
            GDOUtils.GetExistingGDO(ApplianceReferences.SinkNormal),
            GDOUtils.GetExistingGDO(ApplianceReferences.Bin),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.ItemSourceReservation),
            GDOUtils.GetExistingGDO(ApplianceReferences.BlueprintCabinet),
            GDOUtils.GetExistingGDO(ApplianceReferences.LeftoversBagStation)}; //((LayoutProfile)GDOUtils.GetExistingGDO(LayoutProfileReferences.TurboDinerLayout)).RequiredAppliances;
        public override GameDataObject Table => (GDOUtils.GetExistingGDO(ApplianceReferences.TablePermanentConsumables));
        public override GameDataObject Counter => ((LayoutProfile)GDOUtils.GetExistingGDO(LayoutProfileReferences.DinerLayout)).Counter;

        public override Appliance ExternalBin => ((LayoutProfile)GDOUtils.GetExistingGDO(LayoutProfileReferences.DinerLayout)).ExternalBin;
        public static LayoutGraph GenerateLayout(string graphName)
        {

            // Creating the graph

            LayoutGraph graph = ScriptableObject.CreateInstance<LayoutGraph>();

            // Creating all the nodes

            FilterAdjacentPair FilterAdjacentPair0 = ScriptableObject.CreateInstance<FilterAdjacentPair>();
            FilterOnePerPair FilterOnePerPair0 = ScriptableObject.CreateInstance<FilterOnePerPair>();
            SwitchFeatures SwitchFeatures0 = ScriptableObject.CreateInstance<SwitchFeatures>();
            SwitchFeatures SwitchFeatures1 = ScriptableObject.CreateInstance<SwitchFeatures>();
            SwitchFeatures SwitchFeatures2 = ScriptableObject.CreateInstance<SwitchFeatures>();
            AppendFeatures AppendFeatures0 = ScriptableObject.CreateInstance<AppendFeatures>();
            AppendFeatures AppendFeatures1 = ScriptableObject.CreateInstance<AppendFeatures>();
            CreateFrontDoor CreateFrontDoor0 = ScriptableObject.CreateInstance<CreateFrontDoor>();
            AppendFeatures AppendFeatures2 = ScriptableObject.CreateInstance<AppendFeatures>();
            RequireFeatures RequireFeatures0 = ScriptableObject.CreateInstance<RequireFeatures>();
            RecentreLayout RecentreLayout0 = ScriptableObject.CreateInstance<RecentreLayout>();
            Output Output0 = ScriptableObject.CreateInstance<Output>();
            FilterAdjacentPair FilterAdjacentPair1 = ScriptableObject.CreateInstance<FilterAdjacentPair>();
            PadWithRoom PadWithRoom0 = ScriptableObject.CreateInstance<PadWithRoom>();
            PadWithRoom PadWithRoom1 = ScriptableObject.CreateInstance<PadWithRoom>();
            SplitRooms SplitRooms0 = ScriptableObject.CreateInstance<SplitRooms>();
            RoomGrid RoomGrid0 = ScriptableObject.CreateInstance<RoomGrid>();
            MergeRoomsByType MergeRoomsByType0 = ScriptableObject.CreateInstance<MergeRoomsByType>();
            RecentreLayout RecentreLayout1 = ScriptableObject.CreateInstance<RecentreLayout>();
            FindAllFeatures FindAllFeatures0 = ScriptableObject.CreateInstance<FindAllFeatures>();
            FilterByRoom FilterByRoom0 = ScriptableObject.CreateInstance<FilterByRoom>();
            FilterByRoom FilterByRoom1 = ScriptableObject.CreateInstance<FilterByRoom>();
            FilterByRoom FilterByRoom2 = ScriptableObject.CreateInstance<FilterByRoom>();

            // Setting all the values

            FilterAdjacentPair0.FixSeed = 0;
            FilterAdjacentPair0.position = new Vector2(750f, 0);
            FilterOnePerPair0.FixSeed = 0;
            FilterOnePerPair0.position = new Vector2(975f, 0);
            SwitchFeatures0.SetToFeature = FeatureType.EmployeesOnlyDoor;
            SwitchFeatures0.FixSeed = 0;
            SwitchFeatures0.position = new Vector2(1150f, 0);
            SwitchFeatures1.SetToFeature = FeatureType.Hatch;
            SwitchFeatures1.FixSeed = 0;
            SwitchFeatures1.position = new Vector2(1148f, 450);
            SwitchFeatures2.SetToFeature = FeatureType.DoorReversed;
            SwitchFeatures2.FixSeed = 0;
            SwitchFeatures2.position = new Vector2(1148f, 225);
            AppendFeatures0.FixSeed = 0;
            AppendFeatures0.position = new Vector2(1348f, 225);
            AppendFeatures1.FixSeed = 0;
            AppendFeatures1.position = new Vector2(1398f, -50);
            CreateFrontDoor0.Type = RoomType.Garden;
            CreateFrontDoor0.ForceFirstHalf = false;
            CreateFrontDoor0.FixSeed = 0;
            CreateFrontDoor0.position = new Vector2(98f, -50);
            AppendFeatures2.FixSeed = 0;
            AppendFeatures2.position = new Vector2(1623f, -50);
            RequireFeatures0.Type = FeatureType.Hatch;
            RequireFeatures0.Minimum = 2;
            RequireFeatures0.ResultStatus = true;
            RequireFeatures0.FixSeed = 0;
            RequireFeatures0.position = new Vector2(1973f, -50);
            RecentreLayout0.FixSeed = 0;
            RecentreLayout0.position = new Vector2(1798f, -50);
            Output0.FixSeed = 0;
            Output0.position = new Vector2(2148f, -50);
            FilterAdjacentPair1.FixSeed = 7;
            FilterAdjacentPair1.position = new Vector2(848f, 225);
            PadWithRoom0.Type = RoomType.Dining;
            PadWithRoom0.Above = 0;
            PadWithRoom0.Left = 3;
            PadWithRoom0.Right = 0;
            PadWithRoom0.Below = 0;
            PadWithRoom0.FixSeed = 0;
            PadWithRoom0.position = new Vector2(-802f, 25);
            PadWithRoom1.Type = RoomType.Garden;
            PadWithRoom1.Above = 0;
            PadWithRoom1.Left = 0;
            PadWithRoom1.Right = 0;
            PadWithRoom1.Below = 3;
            PadWithRoom1.FixSeed = 0;
            PadWithRoom1.position = new Vector2(-627f, 25);
            SplitRooms0.UniformX = 1;
            SplitRooms0.UniformY = 1;
            SplitRooms0.RandomX = 0;
            SplitRooms0.RandomY = 0;
            SplitRooms0.FixSeed = 0;
            SplitRooms0.position = new Vector2(-452f, 25);
            RoomGrid0.Width = 6;
            RoomGrid0.Height = 3;
            RoomGrid0.Type = RoomType.Kitchen;
            RoomGrid0.SetType = true;
            RoomGrid0.FixSeed = 0;
            RoomGrid0.position = new Vector2(-977f, 25);
            MergeRoomsByType0.FixSeed = 0;
            MergeRoomsByType0.position = new Vector2(-277f, 25);
            RecentreLayout1.FixSeed = 0;
            RecentreLayout1.position = new Vector2(-102f, 25);
            FindAllFeatures0.Feature = FeatureType.Door;
            FindAllFeatures0.FixSeed = 0;
            FindAllFeatures0.position = new Vector2(98f, 100);
            FilterByRoom0.RemoveMode = false;
            FilterByRoom0.Type1 = RoomType.Kitchen;
            FilterByRoom0.FilterSecond = true;
            FilterByRoom0.Type2 = RoomType.Dining;
            FilterByRoom0.FixSeed = 0;
            FilterByRoom0.position = new Vector2(525f, 225);
            FilterByRoom1.RemoveMode = false;
            FilterByRoom1.Type1 = RoomType.Garden;
            FilterByRoom1.FilterSecond = true;
            FilterByRoom1.Type2 = RoomType.Dining;
            FilterByRoom1.FixSeed = 0;
            FilterByRoom1.position = new Vector2(525f, 0);
            FilterByRoom2.RemoveMode = false;
            FilterByRoom2.Type1 = RoomType.Kitchen;
            FilterByRoom2.FilterSecond = true;
            FilterByRoom2.Type2 = RoomType.Garden;
            FilterByRoom2.FixSeed = 0;
            FilterByRoom2.position = new Vector2(525f, 450);

            // Connecting all the nodes

            FilterAdjacentPair0.GetPort("Input").Connect(FilterByRoom1.GetPort("Output"));
            FilterOnePerPair0.GetPort("Input").Connect(FilterAdjacentPair0.GetPort("Output"));
            SwitchFeatures0.GetPort("Input").Connect(FilterOnePerPair0.GetPort("Output"));
            SwitchFeatures1.GetPort("Input").Connect(FilterByRoom2.GetPort("Output"));
            SwitchFeatures2.GetPort("Input").Connect(FilterAdjacentPair1.GetPort("Output"));
            AppendFeatures0.GetPort("AppendFrom").Connect(SwitchFeatures1.GetPort("Output"));
            AppendFeatures0.GetPort("Input").Connect(SwitchFeatures2.GetPort("Output"));
            AppendFeatures1.GetPort("AppendFrom").Connect(SwitchFeatures0.GetPort("Output"));
            AppendFeatures1.GetPort("Input").Connect(CreateFrontDoor0.GetPort("Output"));
            CreateFrontDoor0.GetPort("Input").Connect(RecentreLayout1.GetPort("Output"));
            AppendFeatures2.GetPort("AppendFrom").Connect(AppendFeatures0.GetPort("Output"));
            AppendFeatures2.GetPort("Input").Connect(AppendFeatures1.GetPort("Output"));
            RequireFeatures0.GetPort("Input").Connect(RecentreLayout0.GetPort("Output"));
            RecentreLayout0.GetPort("Input").Connect(AppendFeatures2.GetPort("Output"));
            Output0.GetPort("Input").Connect(RequireFeatures0.GetPort("Output"));
            FilterAdjacentPair1.GetPort("Input").Connect(FilterByRoom0.GetPort("Output"));
            PadWithRoom0.GetPort("Input").Connect(RoomGrid0.GetPort("Output"));
            PadWithRoom1.GetPort("Input").Connect(PadWithRoom0.GetPort("Output"));
            SplitRooms0.GetPort("Input").Connect(PadWithRoom1.GetPort("Output"));
            MergeRoomsByType0.GetPort("Input").Connect(SplitRooms0.GetPort("Output"));
            RecentreLayout1.GetPort("Input").Connect(MergeRoomsByType0.GetPort("Output"));
            FindAllFeatures0.GetPort("Input").Connect(RecentreLayout1.GetPort("Output"));
            FilterByRoom0.GetPort("Input").Connect(FindAllFeatures0.GetPort("Output"));
            FilterByRoom1.GetPort("Input").Connect(FindAllFeatures0.GetPort("Output"));
            FilterByRoom2.GetPort("Input").Connect(FindAllFeatures0.GetPort("Output"));

            // Adding all the nodes to the graph and setting the graph

            graph.nodes.Add(FilterAdjacentPair0);
            FilterAdjacentPair0.graph = graph;
            graph.nodes.Add(FilterOnePerPair0);
            FilterOnePerPair0.graph = graph;
            graph.nodes.Add(SwitchFeatures0);
            SwitchFeatures0.graph = graph;
            graph.nodes.Add(SwitchFeatures1);
            SwitchFeatures1.graph = graph;
            graph.nodes.Add(SwitchFeatures2);
            SwitchFeatures2.graph = graph;
            graph.nodes.Add(AppendFeatures0);
            AppendFeatures0.graph = graph;
            graph.nodes.Add(AppendFeatures1);
            AppendFeatures1.graph = graph;
            graph.nodes.Add(CreateFrontDoor0);
            CreateFrontDoor0.graph = graph;
            graph.nodes.Add(AppendFeatures2);
            AppendFeatures2.graph = graph;
            graph.nodes.Add(RequireFeatures0);
            RequireFeatures0.graph = graph;
            graph.nodes.Add(RecentreLayout0);
            RecentreLayout0.graph = graph;
            graph.nodes.Add(Output0);
            Output0.graph = graph;
            graph.nodes.Add(FilterAdjacentPair1);
            FilterAdjacentPair1.graph = graph;
            graph.nodes.Add(PadWithRoom0);
            PadWithRoom0.graph = graph;
            graph.nodes.Add(PadWithRoom1);
            PadWithRoom1.graph = graph;
            graph.nodes.Add(SplitRooms0);
            SplitRooms0.graph = graph;
            graph.nodes.Add(RoomGrid0);
            RoomGrid0.graph = graph;
            graph.nodes.Add(MergeRoomsByType0);
            MergeRoomsByType0.graph = graph;
            graph.nodes.Add(RecentreLayout1);
            RecentreLayout1.graph = graph;
            graph.nodes.Add(FindAllFeatures0);
            FindAllFeatures0.graph = graph;
            graph.nodes.Add(FilterByRoom0);
            FilterByRoom0.graph = graph;
            graph.nodes.Add(FilterByRoom1);
            FilterByRoom1.graph = graph;
            graph.nodes.Add(FilterByRoom2);
            FilterByRoom2.graph = graph;
            graph.name = graphName;

            return graph;
        }


    }
}