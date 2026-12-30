using UnityEngine;

public class GameWorldManager : MonoBehaviour
{
    [Header("Game World Settings")]
    public Vector3 playerSpawnPosition;
    
    [Header("Pause Menu Settings")]
    [SerializeField] private GameObject pauseMenuUI;

    [Header("Pop-Up Message Settings")]
    [SerializeField] private GameObject popUpParent;
    //
    internal GameObject playerInstance;
    internal MissionData currentMissionData;
    internal int currentMissionChapterIndex = 0;
    public MissionData previewMission;
    // pause scenes
    private bool isPaused = false;


    public MissionChapter currentChapter
    {
        get
        {
            if (currentMissionData != null && currentMissionData.missionChapters != null && currentMissionChapterIndex >= 0 && currentMissionChapterIndex < currentMissionData.missionChapters.Count)
            {
                return currentMissionData.missionChapters[currentMissionChapterIndex];
            }
            else
            {
                Debug.LogWarning("GameWorldManager: Current mission chapter is not available.");
                return null;
            }
        }
    }
    

    void Start()
    {
        InitializePlayer(playerSpawnPosition);
        CustomInput.Instance.HideCursor();
        pauseMenuUI.SetActive(false);
    }

    void Update()
    {
        if (CustomInput.Instance.pauseGame)
        {
            PauseResume(!isPaused);
        }
    }

    private void InitializePlayer(Vector3 spawnPosition)
    {
        
        playerInstance = Instantiate(
            GlobalDataManager.Instance.playerPrefab, 
            spawnPosition, 
            Quaternion.identity
        );
        PlayerManager playerManager = playerInstance.GetComponentInChildren<PlayerManager>(true);
        if (playerManager == null)
        {
            Debug.LogError("GameWorldManager: the instantiated player prefab has no PlayerType component.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameWorldManager: GameManager.Instance is not available.");
            return;
        }

        playerManager.Initialize(GameManager.Instance.selectedPlayerType);
    }

    public void ShowPopUpMessage(string message)
    {
        
    }

    private void PauseResume(bool pause)
    {
        isPaused = pause;
        pauseMenuUI.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
    }
}
