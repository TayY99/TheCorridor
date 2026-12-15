using UnityEngine;

public class DoorMovement : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public GameObject intText; // "Press E" prompt

    [Header("Animation Settings")]
    public Animator doorAnimator; // Assign in Inspector
    private bool isOpen = false;

    [Header("Optional Sound")]
    public AudioClip openSound;
    public AudioClip closeSound;
    private AudioSource audioSource;

    void Start()
    {
        // Assign Animator if not set
        if (doorAnimator == null)
            doorAnimator = GetComponent<Animator>();

        // Assign AudioSource or create one if needed
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (openSound != null || closeSound != null))
            audioSource = gameObject.AddComponent<AudioSource>();

        // Assign interaction text if not set
        if (intText == null)
            intText = GameObject.FindGameObjectWithTag("InteractText");

        if (intText != null)
            intText.SetActive(false);
    }

    void Update()
    {
        // Cast ray from camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            // Check if we hit this door (or child)
            if (hit.collider.transform.IsChildOf(transform))
            {
                if (intText != null) intText.SetActive(true);

                // Check for input
                if (Input.GetKeyDown(KeyCode.E))
                    ToggleDoor();
            }
            else
            {
                if (intText != null) intText.SetActive(false);
            }
        }
        else
        {
            if (intText != null) intText.SetActive(false);
        }
    }

    private void ToggleDoor()
    {
        if (doorAnimator != null)
        {
            isOpen = !isOpen;
            doorAnimator.SetBool("isOpen", isOpen);
        }

        // Play the correct sound
        if (audioSource != null)
        {
            if (isOpen && openSound != null)
                audioSource.PlayOneShot(openSound);
            else if (!isOpen && closeSound != null)
                audioSource.PlayOneShot(closeSound);
        }
    }

    public bool IsOpen => isOpen;
}
