using UnityEngine;

public class HorrorCreepySounds : MonoBehaviour
{
    [Header("Creepy Sounds Settings")]
    public AudioClip[] creepySounds;   // Assign your scary clips here
    public float minTime = 3f;         // min time between sounds
    public float maxTime = 10f;        // max time between sounds
    public float minVolume = 0.3f;
    public float maxVolume = 0.6f;
    public float minPitch = 0.8f;
    public float maxPitch = 1.2f;

    [Header("Optional 3D Zones")]
    public Transform[] soundZones;     // positions where sounds can come from
    public Transform player;           // player Transform to calculate distance
    public float maxDistance = 15f;    // max distance at which sound can be heard

    private AudioSource audioSource;

    void Start()
    {
        // Create AudioSource if missing
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.spatialBlend = 1f; // 3D sound
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = 1f;
        audioSource.maxDistance = maxDistance;

        // Start the first creepy sound
        Invoke("PlayCreepySound", Random.Range(minTime, maxTime));
    }

    void PlayCreepySound()
    {
        if (creepySounds.Length == 0) return;

        // Pick a random clip
        AudioClip clip = creepySounds[Random.Range(0, creepySounds.Length)];

        // Randomize pitch and volume
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.volume = Random.Range(minVolume, maxVolume);

        // Pick a random zone if available
        if (soundZones.Length > 0)
        {
            Transform zone = soundZones[Random.Range(0, soundZones.Length)];
            audioSource.transform.position = zone.position;
        }
        else
        {
            // Otherwise, place sound near player
            if (player != null)
                audioSource.transform.position = player.position;
        }

        // Play the clip
        audioSource.PlayOneShot(clip);

        // Schedule next
        Invoke("PlayCreepySound", Random.Range(minTime, maxTime));
    }
}
