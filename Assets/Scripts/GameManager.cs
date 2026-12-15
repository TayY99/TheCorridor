using UnityEngine;

// Singleton to track player state across corridors
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Tracks if the player has picked up the keycard
    [HideInInspector]
    public bool hasKeycard = false;

    // Tracks how many switches the player has activated
    [HideInInspector]
    public int switchesActivated = 0;

    void Awake()
    {
        // Ensure only one GameManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persist between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
