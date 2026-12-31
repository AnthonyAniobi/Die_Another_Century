using System.Collections.Generic;
using UnityEngine;


public class MissionData
{
    public GameObject requestingNpc; // the npc requesting the mission
    
    public List<MissionChapter> missionChapters; // the chapters of the mission, each chapter has a target npc and a target location
    public NpcMissionEnum missionType; // the type of mission (request, rescue, escort)
}

public class MissionChapter
{
    public GameObject targetNpc; // the npc that is the target of the mission (the one that needs to be rescued or escorted)
    public GameObject targetLocation; // the location that the npc needs to be escorted to or the location that the rescued npc needs to be taken to

    public List<MissionObstacle> obstacles; // the obstacles in this chapter
    public List<MissionObstacle> returnObstacles; // the obstacles in this chapter when returning if the player is requesting npc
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


