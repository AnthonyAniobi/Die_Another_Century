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
