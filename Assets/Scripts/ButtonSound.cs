using UnityEngine;

public class UIAudioManager : MonoBehaviour
{
    public static UIAudioManager Instance; // singleton for easy access
    private AudioSource audioSource;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persist across scenes
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject); // avoid duplicates
        }
    }

    public void PlayClick(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
