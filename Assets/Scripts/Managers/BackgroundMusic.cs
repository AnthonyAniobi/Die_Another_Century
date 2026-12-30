using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic Instance { get; private set; }
    
    private AudioSource audioSource;
    private float volume = 1.0f; // Default volume

    public float Volume
    {
        get { return volume; }
        set { SetVolume(value); }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
            audioSource.volume = volume;
        }
    }

    void Start()
    {
        PlayMenuMusic();
    }

    void PlayMenuMusic()
    {
        AudioClip menuMusic = GlobalDataManager.Instance.menuMusicClip;
        if(audioSource.isPlaying && audioSource.clip == menuMusic)
        {
            return; // Already playing menu music
        }
        audioSource.clip = menuMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlayGameMusic()
    {
        AudioClip gameMusic = GlobalDataManager.Instance.gameAction1MusicClip;
        if(audioSource.isPlaying && audioSource.clip == gameMusic)
        {
            return; // Already playing game music
        }
        audioSource.clip = gameMusic;
        audioSource.loop = true;
        audioSource.Play();
    }


    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume); // Ensure volume is between 0 and 1
        audioSource.volume = volume;
    }


    public void PlayShootingSound(WeaponType weaponType)
    {
        AudioClip shootingSound = GlobalDataManager.Instance.GetWeaponShotClip(weaponType);
        if (shootingSound == null)
        {
            Debug.LogWarning("Shooting sound not found for weapon type: " + weaponType);
            return;
        }
        audioSource.PlayOneShot(shootingSound);
    }
    

}
