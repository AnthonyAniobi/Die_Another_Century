using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum MissionEnum
{
    None,
    RescueFarmerWife,
    RescueWomansHusband,
    RescueFarmerWorkers
}

static public class AllMissions
{
    // enemy spawn locations that can be used for different missions
    // start path is the path from start of player to the cross road
    static internal List<SpawnLocation> startPath = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(210f, 1.78f, 166.89f), new Vector2(0, 0)),
        new SpawnLocation(new Vector3(222.88f, 1.9f, 173.62f), new Vector2(4, 3)),
        new SpawnLocation(new Vector3(253.37f, 3.11f, 188.42f), new Vector2(0, 0)),
        new SpawnLocation(new Vector3(268.02f, 3.23f, 211.62f), new Vector2(5, 4)),
        new SpawnLocation(new Vector3(303.8f, 3.56f, 203.1f), new Vector2(4, 4)),
    };
    // from start path to the wooden fence area
    static internal List<SpawnLocation> startToWoodenFence = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(343.16f, 3.23f, 211.62f), new Vector2(0, 0), new Vector3(0, 180, 0)),
        new SpawnLocation(new Vector3(377.35f, 3.94f, 258.49f), new Vector2(5, 6)),
        new SpawnLocation(new Vector3(413.23f, 3.86f, 279.6f), new Vector2(6, 6)),
        new SpawnLocation(new Vector3(439.42f, 3.99f, 277.92f), new Vector2(0, 0), new Vector3(0, -90, 0)),
        new SpawnLocation(new Vector3(478.77f, 4.31f, 293.17f), new Vector2(0, 0), new Vector3(0, -117, 0)),
        new SpawnLocation(new Vector3(497.91f, 6.16f, 296.88f), new Vector2(0, 0), new Vector3(0, -117, 0)),
        new SpawnLocation(new Vector3(513.26f, 7.08f, 304.72f), new Vector2(6, 5)),
        new SpawnLocation(new Vector3(529.6f, 7.08f, 314.33f), new Vector2(0, 0), new Vector3(0, 180, 0)),
    };
    // from path to the wooden fence area to tavern
    static internal List<SpawnLocation> pathToWoodenFenceToOutdoorTavern = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(417.86f, 4.04f, 262.7f), new Vector2(5, 5)),
        new SpawnLocation(new Vector3(415.69f, 7.1f, 231.2f), new Vector2(6, 7)),
        new SpawnLocation(new Vector3(425.22f, 8.46f, 199.39f), new Vector2(0, 0), new Vector3(0, -90, 0)),
    };
    static internal List<SpawnLocation> poultryToOutdoorTavern = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(381.74f, 5.83f, 213.29f), new Vector2(0, 0), new Vector3(0, -24, 0)),
        new SpawnLocation(new Vector3(397.92f, 7.37f, 197.86f), new Vector2(4, 5)),
        new SpawnLocation(new Vector3(429.58f, 9f, 185.93f), new Vector2(3, 4)),
    };

    // from start path to the brick fence region
    static internal List<SpawnLocation> startPathToBrickFence = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(312.92f, 3.56f, 241.7f), new Vector2(0, 0), new Vector3(0, 180, 0)),
        new SpawnLocation(new Vector3(327.01f, 7.52f, 268.16f), new Vector2(4, 5)),
        new SpawnLocation(new Vector3(327.86f, 7.35f, 284.98f), new Vector2(0, 0), new Vector3(0, 90, 0))
    };
    // from the brick fence left gate to the small house
    static internal List<SpawnLocation> brickHouseLeftGateToSmallHouse = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(294.91f, 7.35f, 338.6f), new Vector2(0, 0), new Vector3(0, 180, 0)),
        new SpawnLocation(new Vector3(271.24f, 7.35f, 353.74f), new Vector2(5, 6) ),
        new SpawnLocation(new Vector3(258f, 7.35f, 382.2f), new Vector2(4, 5))
    };

    // within the wooden fence area
    static internal List<SpawnLocation> woodenFenceArea = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(530.9f, 7.1f, 327.05f), new Vector2(0, 0), new Vector3(0, 180, 0)),
        new SpawnLocation(new Vector3(522.77f, 7.1f, 339.36f), new Vector2(4, 5)),
        new SpawnLocation(new Vector3(545.97f, 7.1f, 339.36f), new Vector2(0, 0), new Vector3(0, -90, 0)),
        new SpawnLocation(new Vector3(548.13f, 7.1f, 328.43f), new Vector2(0, 0), new Vector3(0, -90, 0)),
        new SpawnLocation(new Vector3(526.61f, 7.1f, 349.99f), new Vector2(8, 7)),
    };

    static internal List<SpawnLocation> brickFenceArea = new List<SpawnLocation>
    {
        new SpawnLocation(new Vector3(332.709f,7.09f,302.98f), new Vector2(0, 0), new Vector3(0, 180, 0)),
        new SpawnLocation(new Vector3(321.769f,7.09f,311.01f), new Vector2(5, 6) ),
        new SpawnLocation(new Vector3(340.92f,7.09f,334.88f), new Vector2(4, 5)),
        new SpawnLocation(new Vector3(325.05f,7.09f,353.17f), new Vector2(0, 0), new Vector3(0, 180, 0)),
    };

    // GetMissionData
    static internal MissionData GetMissionData(this MissionEnum missionEnum)
    {
        switch (missionEnum)
        {
            case MissionEnum.RescueFarmerWife:
                return rescueFarmerWife;
            case MissionEnum.RescueWomansHusband:
                return rescueWomansHusband;
            case MissionEnum.RescueFarmerWorkers:
                return rescueFarmerWorker;
            default:
                return null;
        }
    }

    // first mission: rescue farmer wife from bandits in wooden fence area
    static internal MissionData rescueFarmerWife = new MissionData(
        missionTitle: "Rescue the Farmer's Wife",
        missionDescription: "The farmer's wife has been captured by bandits in the wooden fence area. You must rescue her before it's too late.",
        missionType: NpcMissionEnum.Request,
        targetRegion: new TargetRegion(new Vector3(191.67f,1.52f,169.47f), 2f),
        missionChapters: new List<MissionChapter>
        {
            new MissionChapter(
                targetNpc: NpcTypeEnum.Woman,
                targetLocation: new SpawnLocation(
                    new Vector3(502.54f,7.90f,344.61f),
                    new Vector2(0, 0),
                    new Vector3(0, 90, 0)
                ),
                obstacles: startPath
                    .Concat(startToWoodenFence)
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                returnObstacles: startToWoodenFence
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                enemyTypes: new List<EnemyTypeEnum> { EnemyTypeEnum.Brute }
            )
        }
    );
    // second mission: rescue farmer wife's husband from bandits in wooden fence area
    static internal MissionData rescueWomansHusband = new MissionData(
        missionTitle: "Rescue the Farmer's Wife's Husband",
        missionDescription: "The farmer's wife's husband has been captured by bandits in the wooden fence area. You must rescue him before it's too late.",
        missionType: NpcMissionEnum.Request,
        targetRegion: new TargetRegion(new Vector3(243.24f,2.01f,198.72f), 2f),
        missionChapters: new List<MissionChapter>
        {
            new MissionChapter(
                targetNpc: NpcTypeEnum.Farmer,
                targetLocation: new SpawnLocation(
                    new Vector3(549.034f,7.429f,352.73f),
                    new Vector2(0, 0),
                    new Vector3(0, -90, 0)
                ),
                obstacles: startPath
                    .Concat(startToWoodenFence)
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                returnObstacles: startToWoodenFence
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                enemyTypes: new List<EnemyTypeEnum> { EnemyTypeEnum.Brute }
            )
        }
    );
    // second mission: rescue farmer workman from bandits in brick fence area
    static internal MissionData rescueFarmerWorker = new MissionData(
        missionTitle: "Rescue the Farmer's Worker",
        missionDescription: "The farmer's worker has been captured by bandits in the brick fence area. You must rescue him before it's too late.",
        missionType: NpcMissionEnum.Request,
        targetRegion: new TargetRegion(new Vector3(394.989f,7.159f,227.86f), 2f),
        missionChapters: new List<MissionChapter>
        {
            new MissionChapter(
                targetNpc: NpcTypeEnum.YoungVillager,
                targetLocation: new SpawnLocation(
                    new Vector3(313.049f,7.329f,318.299f),
                    new Vector2(0, 0),
                    new Vector3(0, 0, 0)
                ),
                obstacles: startPath
                    .Concat(startToWoodenFence)
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                returnObstacles: startToWoodenFence
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                enemyTypes: new List<EnemyTypeEnum> { EnemyTypeEnum.Brute, EnemyTypeEnum.Ninja }
            ),
            new MissionChapter(
                targetNpc: NpcTypeEnum.YoungVillager,
                targetLocation: new SpawnLocation(
                    new Vector3(355.5f,7.329f,328.82f),
                    new Vector2(0, 0),
                    new Vector3(0, 0, 0)
                ),
                obstacles: startPath
                    .Concat(startToWoodenFence)
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                returnObstacles: startToWoodenFence
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                enemyTypes: new List<EnemyTypeEnum> { EnemyTypeEnum.Brute, EnemyTypeEnum.Ninja }
            ),
            new MissionChapter(
                targetNpc: NpcTypeEnum.YoungVillager,
                targetLocation: new SpawnLocation(
                    new Vector3(354.66f,7.329f,313.799f),
                    new Vector2(0, 0),
                    new Vector3(0, -90, 0)
                ),
                obstacles: startPath
                    .Concat(startToWoodenFence)
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                returnObstacles: startToWoodenFence
                    .Concat(woodenFenceArea)
                    .Select(spawnLocation => new MissionObstacle(
                        EnemyTypeEnum.Brute,
                        spawnLocation.spawnLocation,
                        spawnLocation.patrolArea,
                        spawnLocation.direction))
                    .ToList(),
                enemyTypes: new List<EnemyTypeEnum> { EnemyTypeEnum.Brute, EnemyTypeEnum.Ninja }
            )
        }
    );
}