using UnityEngine;

public class FootstepController : MonoBehaviour
{
    [Header("Footstep Settings")]
    public AudioClip[] footstepClips;  // Assign your .wav clips here
    public float stepRate = 0.5f;      // Time between steps

    private AudioSource audioSource;
    private float stepCooldown;

    void Start()
    {
        // Try to get an existing AudioSource
        audioSource = GetComponent<AudioSource>();

        // If none exists, add one
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Optional: set spatial blend for 3D footsteps
        audioSource.spatialBlend = 1f;
        audioSource.volume = 1f; // adjust as needed
    }

    void Update()
    {
        // Check movement input
        if (Input.GetAxis("Vertical") != 0 || Input.GetAxis("Horizontal") != 0)
        {
            if (Time.time >= stepCooldown && footstepClips.Length > 0)
            {
                AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
                audioSource.PlayOneShot(clip);

                stepCooldown = Time.time + stepRate;
            }
        }
    }
}
