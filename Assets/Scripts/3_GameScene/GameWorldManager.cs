using UnityEngine;

public class GameWorldManager : MonoBehaviour
{
    [Header("Game World Settings")]
    
    public Vector3 playerSpawnPosition;

    //
    private GameObject playerInstance;

    void Start()
    {
        InitializePlayer(playerSpawnPosition);
    }

    private void InitializePlayer(Vector3 spawnPosition)
    {
        
        playerInstance = Instantiate(
            GlobalDataManager.Instance.playerPrefab
            , spawnPosition, Quaternion.identity);
        PlayerType playerType = playerInstance.GetComponentInChildren<PlayerType>(true);
        if (playerType == null)
        {
            Debug.LogError("GameWorldManager: the instantiated player prefab has no PlayerType component.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameWorldManager: GameManager.Instance is not available.");
            return;
        }

        // playerType.InitializePlayerType(GameManager.Instance.selectedPlayerType);
    }

    public void ShowPopUpMessage(string message)
    {
        
    }
}
