using UnityEngine;

public class FarmerNPC : MonoBehaviour
{
    [SerializeField] private GameObject hat;
    [SerializeField] private GameObject pitchfork;
    [SerializeField] private Canvas canvas;

    public bool isHatVisible = true;
    public bool isPitchforkVisible = true;

    void Start()
    {
        canvas.worldCamera = Camera.main;
        UpdateAppearance();
    }

    void Update()
    {
        // Make the canvas face the camera
        if (canvas != null && Camera.main != null)
        {
            canvas.transform.LookAt(Camera.main.transform);
            canvas.transform.Rotate(0, 180, 0); // Rotate to face the camera correctly
        }
    }

    void Initialize(bool hatVisible, bool pitchforkVisible)
    {
        isHatVisible = hatVisible;
        isPitchforkVisible = pitchforkVisible;
        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        hat.SetActive(isHatVisible);
        pitchfork.SetActive(isPitchforkVisible);
    }

    
}
