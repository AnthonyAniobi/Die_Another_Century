using UnityEngine;

public class NpcData
{
    
}

public enum NpcTypeEnum
{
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
    // change rescue type 
    public static bool IsRescueType(this NpcTypeEnum npcType)
    {
        return 
        npcType == NpcTypeEnum.Farmer || 
        npcType == NpcTypeEnum.Villager || 
        npcType == NpcTypeEnum.YoungVillager || 
        npcType == NpcTypeEnum.Woman ||
        npcType == NpcTypeEnum.Cow;
    }

    public static bool IsAnimalType(this NpcTypeEnum npcType)
    {
        return 
        npcType == NpcTypeEnum.Cow || 
        npcType == NpcTypeEnum.Chicken || 
        npcType == NpcTypeEnum.Rabbit;
    }

    public static float MoveSpeed(this NpcTypeEnum npcType)
    {
        return 2f;
    }
    public static float RunSpeed(this NpcTypeEnum npcType)
    {
        return 5.335f;
    }
    public static float RotationSmoothTime(this NpcTypeEnum npcType)
    {
        return 0.12f;
    }
    public static float SpeedChangeRate(this NpcTypeEnum npcType)
    {
        return 10f;
    }
    public static AudioClip LandingAudioClip(this NpcTypeEnum npcType)
    {
        return GlobalDataManager.Instance.playerLandingClip;
    }
    public static AudioClip[] FootstepAudioClips(this NpcTypeEnum npcType)
    {
        return GlobalDataManager.Instance.playerFootstepClips;
    }
    public static float MovementTimeLowerRange(this NpcTypeEnum npcType)
    {
        return 2.0f;
    }
    public static float MovementTimeUpperRange(this NpcTypeEnum npcType)
    {
        return 5.0f;
    }
    public static float WaitTimeLowerRange(this NpcTypeEnum npcType)
    {
        return 1.0f;
    }
    public static float WaitTimeUpperRange(this NpcTypeEnum npcType)
    {
        return 3.0f;
    }
}