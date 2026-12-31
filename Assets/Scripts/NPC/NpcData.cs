using UnityEngine;

public class NpcData
{
    
}

public enum NpcTypeEnum
{
    MordernWorker,
    MordernWoman,
    Farmer, // has a hat and pitchfork
    Villager, // has a hat and no pitchfork
    YoungVillager, // has no hat and no pitchfork
    Woman,
    Chicken,
    Cow,
    Rabbit   
}

public enum NpcMissionEnum
{
    Request, // asks player to do something for them
    Rescue, // player must rescue them from a situation
    Escort, // player must escort them to a location
}

public enum NpcStateEnum
{
    NotStarted, // NPC has not started their mission yet
    Negotiating, // NPC is negotiating with the player
    Started, // NPC has started their mission
    Lost, // NPC is lost amid the mission
    Rescued, // NPC has been rescued by the player
}

static class NpcStateEnumExtensions
{
    public static bool MissionInProgress(this NpcStateEnum state)
    {
        return state == NpcStateEnum.Started || state == NpcStateEnum.Lost;
    }
}