using UnityEngine;

public class CorridorAmbianceManager : MonoBehaviour
{
    [Header("Base Ambiance")]
    public AudioSource baseDroneSource;   // assign AudioSource in Inspector
    public AudioClip baseDrone;           // looping drone
    public float baseVolume = 0.3f;       // full starting volume

    [Header("Random Creepy Sounds")]
    public AudioClip[] creepySounds;      // creaks, whispers, footsteps
    public float minTime = 5f;            // min interval
    public float maxTime = 15f;           // max interval
    public float randomVolumeMin = 0.3f;
    public float randomVolumeMax = 0.6f;
    public float minPitch = 0.8f;
    public float maxPitch = 1.2f;

    [Header("Proximity Settings")]
    public Transform player;
    public Transform[] soundZones;        // zones for creepy sounds
    public float maxDistance = 10f;

    private AudioSource creepySource;

    void Awake()
    {
        // Persist across scenes
        DontDestroyOnLoad(gameObject);

        // Ensure base drone is set up
        if (baseDroneSource == null)
        {
            baseDroneSource = gameObject.AddComponent<AudioSource>();
            baseDroneSource.loop = true;
            baseDroneSource.spatialBlend = 0f; // 2D
        }

        baseDroneSource.clip = baseDrone;
        baseDroneSource.volume = baseVolume;  // start immediately at full volume
        if (!baseDroneSource.isPlaying) baseDroneSource.Play();

        // Creepy sounds AudioSource
        creepySource = gameObject.AddComponent<AudioSource>();
        creepySource.spatialBlend = 1f; // 3D
        creepySource.rolloffMode = AudioRolloffMode.Linear;
        creepySource.minDistance = 1f;
        creepySource.maxDistance = maxDistance;
    }

    void Start()
    {
        // Start random creepy sounds
        Invoke("PlayRandomCreep", Random.Range(minTime, maxTime));
    }

    void PlayRandomCreep()
    {
        if (creepySounds.Length == 0) return;

        AudioClip clip = creepySounds[Random.Range(0, creepySounds.Length)];

        // Randomize pitch & volume
        creepySource.pitch = Random.Range(minPitch, maxPitch);
        creepySource.volume = Random.Range(randomVolumeMin, randomVolumeMax);

        // Pick a random zone if available
        if (soundZones.Length > 0)
        {
            Transform zone = soundZones[Random.Range(0, soundZones.Length)];
            creepySource.transform.position = zone.position;
        }
        else if (player != null)
        {
            // fallback: near player
            creepySource.transform.position = player.position;
        }

        creepySource.PlayOneShot(clip);

        // Schedule next creepy sound
        Invoke("PlayRandomCreep", Random.Range(minTime, maxTime));
    }

    void Update()
    {
        // Optional: adjust drone volume slightly based on proximity
        if (player != null && soundZones.Length > 0)
        {
            float closestDist = float.MaxValue;
            foreach (var zone in soundZones)
            {
                float dist = Vector3.Distance(player.position, zone.position);
                if (dist < closestDist) closestDist = dist;
            }

            // Only increase volume slightly when close; never below baseVolume
            baseDroneSource.volume = baseVolume + Mathf.Clamp((maxDistance - closestDist) / maxDistance * 0.2f, 0f, 0.2f);
        }
    }
}
