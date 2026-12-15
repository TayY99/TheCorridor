using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public int requiredKeyID;                     
    public float interactionDistance = 3f;
    public Collider interactionCollider; // small child handle collider

    [Header("UI & Dialogue")]
    public GameObject intText;                     
    public string successDialogue = "The key fits! The door unlocks.";
    public string wrongDialogue = "This key doesn’t fit...";
    public string noKeyDialogue = "You don’t have a key.";

    [Header("Animation & Sound")]
    public Animator doorAnimator; // assign if not on same object
    private bool isOpen = false;
    public AudioClip openSound;
    public AudioClip closeSound;
    private AudioSource audioSource;

    private DialogueManager dialogueManager;

    // 🔹 NEW: Exit door support
    [Header("Exit Door Settings")]
    public bool isExitDoor = false;                 // Check this only on the exit door
    public EndGameTrigger endGameTrigger;           // Drag the EndGameTrigger object here

    void Start()
    {
        // Animator assignment
        if (doorAnimator == null)
            doorAnimator = GetComponent<Animator>() ?? GetComponentInParent<Animator>();

        // Dialogue manager assignment
        dialogueManager = FindObjectOfType<DialogueManager>();

        // AudioSource assignment
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (openSound != null || closeSound != null))
            audioSource = gameObject.AddComponent<AudioSource>();

        // Interaction text assignment
        if (intText == null)
            intText = GameObject.FindGameObjectWithTag("InteractText");

        if (intText != null)
            intText.SetActive(false);
    }

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            if (hit.collider == interactionCollider)
            {
                if (intText != null) intText.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                    TryOpenDoor();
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

    void TryOpenDoor()
    {
        var playerInv = PlayerInventory.instance;
        if (playerInv == null) return;

        // Player has correct key
        if (playerInv.HasKey(requiredKeyID))
        {
            if (!isOpen)
            {
                if (dialogueManager != null)
                    dialogueManager.StartDialogue(new string[] { successDialogue });

                if (doorAnimator != null)
                    doorAnimator.SetBool("isOpen", true);

                isOpen = true;

                // Play open sound
                if (audioSource != null && openSound != null)
                    audioSource.PlayOneShot(openSound);

            }
        }
        // Player has keys but wrong one
        else if (playerInv.keys.Count > 0)
        {
            if (dialogueManager != null)
                dialogueManager.StartDialogue(new string[] { wrongDialogue });
        }
        // Player has no keys
        else
        {
            if (dialogueManager != null)
                dialogueManager.StartDialogue(new string[] { noKeyDialogue });
        }
    }

    public bool IsOpen => isOpen;
}
