using System.Collections.Generic;
using UnityEngine;


public class MissionData
{
    public TargetRegion targetRegion; // the region where the mission would end
    public List<MissionChapter> missionChapters; // the chapters of the mission, each chapter has a target npc and a target location
    public NpcMissionEnum missionType; // the type of mission (request, rescue, escort)

    public string missionTitle;
    public string missionDescription;

    public MissionData(
        string missionTitle,
        string missionDescription,
        NpcMissionEnum missionType,
        TargetRegion targetRegion,
        List<MissionChapter> missionChapters
    )
    {
        this.missionTitle = missionTitle;
        this.missionDescription = missionDescription;
        this.targetRegion = targetRegion;
        this.missionChapters = missionChapters;
        this.missionType = missionType;
    }
}

public class MissionChapter
{
    public NpcTypeEnum targetNpc; // the npc that is the target of the mission (the one that needs to be rescued or escorted)
    public SpawnLocation targetLocation; // the location where the target npc is located
    public List<MissionObstacle> obstacles; // the obstacles in this chapter
    public List<MissionObstacle> returnObstacles; // the obstacles in this chapter when returning if the player is requesting npc
    public List<EnemyTypeEnum> enemyTypes; // the types of enemies that can spawn in this chapter

    public MissionChapter(
        NpcTypeEnum targetNpc,
        SpawnLocation targetLocation,
        List<MissionObstacle> obstacles,
        List<MissionObstacle> returnObstacles,
        List<EnemyTypeEnum> enemyTypes
    )
    {
        this.targetNpc = targetNpc;
        this.targetLocation = targetLocation;
        this.obstacles = obstacles;
        this.returnObstacles = returnObstacles;
        this.enemyTypes = enemyTypes;
    }
}

public class MissionObstacle
{
    public EnemyTypeEnum enemyType; // the type of enemy that is the obstacle (brute, ninja, wolf, crocodile)
    public Vector3 spawnLocation; // the location where the enemy will spawn
    public Vector2 patrolArea; // the area in which the enemy will patrol (x = width, y = height)
    public Vector3 direction; // the direction in which the enemy will patrol (x = width, y = height, z = depth)

    public MissionObstacle(
        EnemyTypeEnum enemyType,
        Vector3 spawnLocation,
        Vector2 patrolArea,
        Vector3 direction
    )
    {
        this.enemyType = enemyType;
        this.spawnLocation = spawnLocation;
        this.patrolArea = patrolArea;
        this.direction = direction;
    }

    public MissionObstacle(
        EnemyTypeEnum enemyType,
        Vector3 spawnLocation,
        Vector2 patrolArea
    ) : this(enemyType, spawnLocation, patrolArea, Vector3.zero)
    {
    }

    public MissionObstacle(
        EnemyTypeEnum enemyType,
        Vector3 spawnLocation
    ) : this(enemyType, spawnLocation, Vector2.zero, Vector3.zero)
    {
    }
}




public class SpawnLocation
{
    public Vector3 spawnLocation; // the location where the enemy will spawn
    public Vector2 patrolArea; // the area in which the enemy will patrol (x = width, y = height)
    public Vector3 direction; // the direction in which the enemy will patrol (x = width, y = height, z = depth)

    public SpawnLocation(
        Vector3 spawnLocation,
        Vector2 patrolArea,
        Vector3 direction
    )
    {
        this.spawnLocation = spawnLocation;
        this.patrolArea = patrolArea;
        this.direction = direction;
    }

    public SpawnLocation(
        Vector3 spawnLocation,
        Vector2 patrolArea
    ) : this(spawnLocation, patrolArea, Vector3.zero)
    {
    }

    public SpawnLocation(
        Vector3 spawnLocation
    ) : this(spawnLocation, Vector2.zero, Vector3.zero)
    {
    }
}


public class TargetRegion
{
    public Vector3 center; // the center of the region
    public float radius; // the radius of the region

    public TargetRegion(
        Vector3 center,
        float radius
    )
    {
        this.center = center;
        this.radius = radius;
    }
}


