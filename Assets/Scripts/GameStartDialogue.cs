using UnityEngine;

public class GameStartDialogue : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public string[] introLines = {
        "Where am I...? I need to find a way out.",
        "A long hallway… so many doors.",
        "Some of them might open… but the one I need is locked.",
        "If I can find the right key, I can get out of here."
    };

    void Start()
    {
        dialogueManager.StartDialogue(introLines);
    }
}
