using UnityEngine;

public class VictimNpcController : NpcController
{
    private float npcRunDistance = 1.5f; // The distance from the player at which the NPC will start running towards the player
    
    private float npcLaggingDistance = 0.2f; // The distance the NPC will lag behind the player when following
    private float npcLostDistance = 5.0f; // The distance at which the NPC will stop following the player
    
    bool isRescuing = false;
    bool isRescued = false;
    // internal variables
    internal NpcStateEnum npcState = NpcStateEnum.NotStarted; // The current state of the NPC
    internal NpcMissionEnum npcMission = NpcMissionEnum.Rescue; // The current mission of the NPC
    private Transform playerTransform;
    private float dieDelay = 1f; // Delay before removing the NPC after death

    // Mission-related methods
    private MissionData missionData;

    public void Initialize(
        NpcMissionEnum npcMission = NpcMissionEnum.Rescue,
        float npcRunDistance = 1.5f,
        float npcLaggingDistance = 0.2f,
        float npcLostDistance = 5.0f,
        float dieDelay = 1f,
        MissionData missionData = null
    )
    {
        this.npcMission = npcMission;
        this.npcRunDistance = npcRunDistance;
        this.npcLaggingDistance = npcLaggingDistance;
        this.npcLostDistance = npcLostDistance;
        this.dieDelay = dieDelay;
        this.missionData = missionData;
        if(missionData == null)
        {
            npcState = NpcStateEnum.Negotiating; // If no mission data is provided, the NPC starts in negotiating state
            ToggleMapIcon(true); // Show map icon for the NPC when negotiating and no mission is provided this means the npc is to be rescued by the player
        }
    }

    void Update()
    {
        if(playerTransform == null)
        {
            return; // No player to follow
        }
        if(npcMission != NpcMissionEnum.Rescue && npcMission != NpcMissionEnum.Escort)
        {
            return; // NPC is not on a rescue or escort mission so it doesn't need to follow
        }
        // if npc has seen the player and the player has accepted the mission
        if(IsPlayerInCloseRange() && npcState.MissionInProgress())
        {
            StopMoving();
            npcState = NpcStateEnum.Started;
            isRescuing = true;
        }
        else
        {
            if(Vector3.Distance(transform.position, playerTransform.position) > npcLostDistance)
            {
                StopMoving();
                npcState = NpcStateEnum.Lost;
                isRescuing = false;
            }
            else
            {
                move = new Vector2(
                    playerTransform.position.x - transform.position.x, 
                    playerTransform.position.z - transform.position.z).normalized;
                sprinting = Vector3.Distance(transform.position, playerTransform.position) > npcRunDistance;
                npcState = NpcStateEnum.Started;
                isRescuing = true;
            }
        }
    }
    
    public override void SetPlayerTransform(Transform player)
    {
        GameWorldManager gameWorldManager = FindAnyObjectByType<GameWorldManager>();
        if(gameWorldManager == null)
        {
            Debug.LogError("GameWorldManager not found in the scene.");
            return;
        }
        if(
            npcState == NpcStateEnum.NotStarted
            && npcMission == NpcMissionEnum.Request
            && gameWorldManager.currentMissionData == null
            && gameWorldManager.previewMission == null
            ) // if the npc mission has not started yet and the npc is requesting a mission and the player has no active mission then start negotiating
        {
            // if the npc mission has not started yet start negotiating
            gameWorldManager.NpcRequestingMission(this, missionData);
            gameWorldManager.ShowPopUpMessage("You have encountered a distressed NPC. Approach them to negotiate their rescue.");
            // npcState = NpcStateEnum.Negotiating;
        }else if(
            npcState == NpcStateEnum.NotStarted 
            && npcMission == NpcMissionEnum.Escort
            && gameWorldManager.currentMissionData == null
        )   // if the npc mission has not started yet and the npc is escorting a mission and the player has no active mission then start negotiating
        {
            npcState = NpcStateEnum.Negotiating;
        }
        // for rescuing npcs they start in negotiating mode. this is because the player
        // negotiates their rescue with the requesting npc. the requesting npc starts the mission
        else if(
            npcState == NpcStateEnum.Negotiating
            && gameWorldManager.currentMissionData != null
            // && (
            //     gameWorldManager.currentMissionData.requestingNpc == this.gameObject
            //     || gameWorldManager.currentChapter.targetNpc == this.gameObject
            // )
        )
        {
            // if the npc is negotiating and the player has accepted the mission then start the mission
            npcState = NpcStateEnum.Started;
            playerTransform = player;
            npcState = NpcStateEnum.Started;
        }
    }

    public override void NpcDies()
    {
        GameWorldManager gameWorldManager = FindAnyObjectByType<GameWorldManager>();
        StopMoving();
        animator.SetTrigger("Die");
        if(gameWorldManager == null)
        {
            Debug.LogError("GameWorldManager not found in the scene.");
        }
        else
        {
            if(gameWorldManager.currentMissionData != null && gameWorldManager.currentChapter != null)
            {
                // if(gameWorldManager.currentChapter.targetNpc == this.gameObject)
                // {
                //     gameWorldManager.ShowPopUpMessage("Mission Failed: Target NPC has died.");
                //     gameWorldManager.currentMissionData = null;
                //     gameWorldManager.currentMissionChapterIndex = 0;
                // }
            }
        }
        RemoveNpcAfterDeath(dieDelay);
    }

    public void MissionAccepted()
    {
        npcState = NpcStateEnum.Started;
        ToggleMapIcon(true);
    }

    private bool IsPlayerInCloseRange()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        return distanceToPlayer <= npcLaggingDistance;
    }
    
    private void StopMoving()
    {
        move = Vector2.zero;
        sprinting = false;
    }
}
