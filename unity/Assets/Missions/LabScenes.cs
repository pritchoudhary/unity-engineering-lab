namespace EngineeringLab.Missions
{
    // Preserve the ten mission indices and append independent analytical labs.
    public static class LabScenes
    {
        public static readonly string[] Names=Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(NativeMission.SceneNames,"PathfindingLab"),"StateMachineLab"),"UtilityLab"),"NavigationCostLab"),"NoiseFieldLab"),"ProceduralTerrainLab"),"RegionsLab"),"ProceduralDungeonLab"),"WaveCollapseLab"),"CoordinateSpaceLab"),"QuaternionLab"),"IKStudio"),"AnimationBlendingLab"),"RopeCableLab"),"CollisionResponseLab"),"BehaviorTreeLab"),"KnowledgeLab"),"GoapLab"),"ReservationLab"),"TaskAllocationLab"),"InfluenceMapLab"),"TacticalCoverLab"),"SquadCoordinationLab"),"GridSightLab"),"HexGridLab");
        public static readonly string[] Titles=Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(Append(NativeMission.Titles,"Warehouse pathfinding"),"State machine scenarios"),"Utility AI decisions"),"Navigation cost field"),"Noise & field explorer"),"Procedural terrain lab"),"Flood fill & regions"),"Procedural dungeon builder"),"Wave function collapse"),"Coordinate space lab"),"Quaternion rotation lab"),"Inverse kinematics lab"),"Animation blending workbench"),"Rope & cable dynamics"),"Collision response lab"),"Behavior tree debugger"),"Knowledge store field station"),"GOAP preparation workshop"),"Reservation traffic control"),"Task allocation dispatch"),"Influence map relay valley"),"Tactical cover selection"),"Squad cooperative crossing"),"Grid sight and memory"),"Hex field operations");
        static string[] Append(string[] source,string item){var result=new string[source.Length+1];System.Array.Copy(source,result,source.Length);result[source.Length]=item;return result;}
    }
}
