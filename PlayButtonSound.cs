using UnityEngine;
using UnityEngine.SceneManagement; // Needed for scene reloading

public class ButtonSoundManager : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip buttonClickSound; // Assign this in the Inspector

    private static ButtonSoundManager instance;

    void Awake()
    {
        // Singleton pattern: Prevent multiple instances
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep it when changing scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
            return;
        }
    }

    void Start()
    {
        // Get or add an AudioSource component
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Ensure proper AudioSource settings
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // ✅ Ensures 2D sound (fixes no sound issue)
        audioSource.volume = 1.0f;
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null && audioSource != null)
        {
            audioSource.Stop();  // Stop any previous sound
            audioSource.PlayOneShot(buttonClickSound);
            Debug.Log("Button clicked, playing sound...");
        }
        else
        {
            Debug.LogWarning("AudioClip or AudioSource is missing!");
        }
    }
}
