using System.Collections.Generic;
using UnityEngine;

static public class AllMissions
{
    
    // enemy spawn locations that can be used for different missions
    // start path is the path from start of player to the cross road
    static internal List<MissionObstacle> startPath = new List<MissionObstacle>
    {
        new MissionObstacle(EnemyTypeEnum.Brute, new Vector3(210f, 1.78f, 166.89f), new Vector2(0, 0)),
        new MissionObstacle(EnemyTypeEnum.Brute, new Vector3(222.88f, 1.9f, 173.62f), new Vector2(4, 3)),
        new MissionObstacle(EnemyTypeEnum.Brute, new Vector3(253.37f, 3.11f, 188.42f), new Vector2(0, 0)),
        new MissionObstacle(EnemyTypeEnum.Brute, new Vector3(268.02f, 3.23f, 211.62f), new Vector2(5, 4)),
        new MissionObstacle(EnemyTypeEnum.Brute, new Vector3(303.8f, 3.56f, 203.1f), new Vector2(4, 4)),
    };
}