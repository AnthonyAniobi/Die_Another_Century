using UnityEngine;
using UnityEngine.UI;

public class GameWorldManager : MonoBehaviour
{
    [Header("Game World Settings")]
    public Vector3 playerSpawnPosition;
    
    [Header("Pause Menu Settings")]
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private Slider volumeSlider;

    [Header("Pop-Up Message Settings")]
    [SerializeField] private GameObject popUpParent;
    [SerializeField] private GameObject popUpPrefab;
    //
    internal GameObject playerInstance;
    internal PlayerManager playerManager;
    internal MissionData currentMissionData = null;
    internal int currentMissionChapterIndex = 0;
    public MissionData previewMission = null;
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
        volumeSlider.value = BackgroundMusic.Instance.Volume; // Set the slider to the current volume
        volumeSlider.onValueChanged.AddListener(delegate { BackgroundMusic.Instance.Volume = volumeSlider.value; });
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
        this.playerManager = playerManager;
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
        GameObject popUpInstance = Instantiate(popUpPrefab, popUpParent.transform);
        PopupController popupController = popUpInstance.GetComponent<PopupController>();
        if (popupController != null)
        {
            popupController.ShowPopup(message);
        }
        else
        {
            Debug.LogError("GameWorldManager: The instantiated pop-up prefab has no PopupController component.");
            Destroy(popUpInstance);
        }
    }

    public void PauseResume(bool pause)
    {
        isPaused = pause;
        pauseMenuUI.SetActive(pause);
        Time.timeScale = pause ? 0f : 1f;
        if (pause)
        {
            CustomInput.Instance.ShowCursor();
            playerManager.GetComponent<PlayerController>().canControlPlayer = false; // Disable player control when paused
        }
        else
        {
            CustomInput.Instance.HideCursor();
            playerManager.GetComponent<PlayerController>().canControlPlayer = true; // Enable player control when resumed
        }
    }
}
