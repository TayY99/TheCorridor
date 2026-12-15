using UnityEngine;

public class GameDialogueTrigger : MonoBehaviour
{
    public DialogueBox dialogueBox;

    // Dialogue lines
    public string[] introDialogue = {
        "You wake up in a dark corridor...",
        "Something feels off..."
    };

    public string[] testKeyDialogue = {
        "You try the keys one by one...",
        "Nothing seems to work..."
    };

    public string[] finalKeyDialogue = {
        "The right key turns in the lock!",
        "The exit door creaks open..."
    };

    void Start()
    {
        // Trigger intro at game start
        dialogueBox.StartDialogue(introDialogue);
    }

    public void TriggerTestKeysDialogue()
    {
        dialogueBox.StartDialogue(testKeyDialogue);
    }

    public void TriggerFinalKeyDialogue()
    {
        dialogueBox.StartDialogue(finalKeyDialogue);
    }
}
