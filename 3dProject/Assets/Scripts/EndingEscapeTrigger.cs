
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndingEscapeTrigger : MonoBehaviour
{
    [Header("Player")]
    public CharacterController player;
    public EndingPlayerMovement playerMovement;
    public MouseMovement mouseMovement;

    [Header("Ending UI")]
    public Image fadePanel;
    public GameObject escapeText;
    public GameObject returnToMenuButton;

    public float fadeDuration = 2f;

    [Header("Scene Settings")]
    public string mainMenuScene = "MainMenu";

    private bool escaped = false;

    void OnTriggerEnter(Collider other)
    {
        if (escaped)
            return;

        if (other == player)
        {
            escaped = true;
            StartCoroutine(EscapeSequence());
        }
    }

    IEnumerator EscapeSequence()
    {
        playerMovement.enabled = false;
        mouseMovement.enabled = false;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / fadeDuration);

            fadePanel.color = new Color(
                0f, 0f, 0f, alpha);

            yield return null;
        }

        fadePanel.color = Color.black;

        yield return new WaitForSeconds(1f);

        escapeText.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        yield return new WaitForSeconds(1f);

        returnToMenuButton.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }
}
