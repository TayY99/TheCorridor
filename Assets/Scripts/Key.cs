using UnityEngine;

public class Key : MonoBehaviour
{
    public int keyID;
    public string pickupDialogue; // e.g., "You picked up a rusty key."
    public GameObject intText;
    public float interactionDistance = 3f;
    public DrawerMovement parentDrawer; // optional

    private DialogueManager dialogueManager;

    void Start()
    {
        dialogueManager = FindObjectOfType<DialogueManager>();
    }

    void Update()
    {
        if (parentDrawer != null && !parentDrawer.IsOpen)
        {
            if (intText != null) intText.SetActive(false);
            return;
        }

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            if (hit.collider == GetComponent<Collider>())
            {
                if (intText != null) intText.SetActive(true);

                if (Input.GetMouseButtonDown(0))
                    Pickup();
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

    void Pickup()
    {
        PlayerInventory.instance.PickUpKey(keyID);

        if (!string.IsNullOrEmpty(pickupDialogue))
            FindObjectOfType<DialogueManager>().StartDialogue(new string[] { pickupDialogue });

        if (intText != null) intText.SetActive(false);
        Destroy(gameObject);
    }
}
