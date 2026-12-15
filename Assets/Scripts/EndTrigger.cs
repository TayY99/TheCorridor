using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class EndGameTrigger : MonoBehaviour
{
    public Image fadePanel; // assign black panel
    public float fadeDuration = 2f;
    public string menuSceneName = "MainMenu";

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;
            StartCoroutine(FadeAndLoadMenu());
        }
    }

    private IEnumerator FadeAndLoadMenu()
    {
        // Stop dialogue
        DialogueManager dm = FindObjectOfType<DialogueManager>();
        if(dm != null && dm.dialoguePanel != null)
            dm.dialoguePanel.SetActive(false);

        // Fade panel
        if (fadePanel != null)
        {
            fadePanel.gameObject.SetActive(true);
            Color color = fadePanel.color;
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                color.a = Mathf.Lerp(0, 1, timer / fadeDuration);
                fadePanel.color = color;
                yield return null;
            }
        }

        // Unlock cursor just in case
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Load Main Menu
        SceneManager.LoadScene(menuSceneName);
    }

}
