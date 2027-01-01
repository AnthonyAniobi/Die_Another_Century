using System.Collections.Generic;
using UnityEngine;

public class ForestWorldBuilder
{
    // the positions of the npcs in the forest world
    public List<NpcPosition> npcPositions = new List<NpcPosition>()
    {
        new NpcPosition(
            NpcTypeEnum.Farmer,
            new SpawnLocation(
                new Vector3(191.6799f,1.5299f,169.479f),
                new Vector2(0f, 0f),
                new Vector3(0f, 180f, 0f)
            ),
            AllMissions.rescueFarmerWife
        ),
        new NpcPosition(
            NpcTypeEnum.Woman,
            new SpawnLocation(
                new Vector3(243.24f,2.019f,198.726f),
                new Vector2(0f, 0f),
                new Vector3(0f, 180f, 0f)
            ),
            AllMissions.rescueWomansHusband
        ),
        new NpcPosition(
            NpcTypeEnum.Villager,
            new SpawnLocation(
                new Vector3(394.989f,7.159f,227.869f),
                new Vector2(0f, 0f),
                new Vector3(0f, 0f, 0f)
            ),
            AllMissions.rescueFarmerWorker
        ),
        
        // Add more NPC positions and their missions here
    };

}


public class NpcPosition
{
    public NpcTypeEnum npcType; // the type of npc (farmer, villager, merchant)
    public SpawnLocation location; // the location where the NPC will spawn
    public MissionData npcMission;
    
    public NpcPosition(
        NpcTypeEnum npcType,
        SpawnLocation location,
        MissionData npcMission
    )
    {
        this.npcType = npcType;
        this.location = location;
        this.npcMission = npcMission;
    }
}

