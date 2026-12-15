using UnityEngine;

public class DrawerMovement : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public GameObject intText; // "Press E" text

    [Header("Animation Settings")]
    public Animator animator; // Assign in Inspector
    private bool isOpen = false;

    [Header("Optional Sound")]
    public AudioClip interactSound;
    private AudioSource audioSource;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && interactSound != null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (intText == null)
            intText = GameObject.FindGameObjectWithTag("InteractText"); // auto-assign by tag

        if (intText != null)
            intText.SetActive(false);

        
    }


    void Update()
    {
        // Cast a ray from the camera
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            if (hit.collider.transform.IsChildOf(transform))
            {
                // Show interaction text
                if (intText != null) intText.SetActive(true);

                // Check for input
                if (Input.GetKeyDown(KeyCode.E))
                    ToggleDrawer();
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

    private void ToggleDrawer()
    {
        if (animator != null)
        {
            isOpen = !isOpen;
            animator.SetBool("isOpen", isOpen);
        }

        if (interactSound != null && audioSource != null)
            audioSource.PlayOneShot(interactSound);
    }

    public bool IsOpen
    {
        get { return isOpen; }
    }

    
}
