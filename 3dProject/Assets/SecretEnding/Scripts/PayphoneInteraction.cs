using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PayphoneInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Camera playerCamera;
    public float interactionDistance = 2.5f;

    [Header("Player Controls")]
    public PlayerMovement playerMovement;
    public MouseMovement mouseMovement;

    [Header("UI References")]
    public GameObject payphonePanel;
    public GameObject phoneNumberNote;
    public TMP_Text dialedNumberText;
    public InnerDialogueManager dialogueManager;

    [Header("Telephone Audio")]
    public AudioSource phoneAudio;

    [Header("Secret Ending")]
    public Image secretFadePanel;
    public GameObject secretEscapeTitle;
    public GameObject secretEndingSubtitle;
    public GameObject secretReturnButton;
    public float fadeDuration = 3f;
    public string mainMenuScene = "MainMenu";

    private string dialedNumber = "";
    private bool keypadOpen = false;
    private bool isCalling = false;
    private bool movementWasEnabled;
    private bool mouseWasEnabled;

    void Start()
    {
        payphonePanel.SetActive(false);

        secretFadePanel.color = new Color(0f, 0f, 0f, 0f);
        secretFadePanel.raycastTarget = false;

        secretEscapeTitle.SetActive(false);
        secretEndingSubtitle.SetActive(false);
        secretReturnButton.SetActive(false);
    }

    void Update()
    {
        if (isCalling || SecretEndingProgress.SecretEndingUnlocked)
            return;

        if (keypadOpen)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKeypad();
            }

            return;
        }

        if (phoneNumberNote.activeSelf ||
            SecretEndingProgress.NoteClosedFrame == Time.frameCount)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );

            if (Physics.Raycast(ray, out RaycastHit hit,
                interactionDistance))
            {
                if (hit.transform == transform ||
                    hit.transform.IsChildOf(transform))
                {
                    OpenKeypad();
                }
            }
        }
    }

    void OpenKeypad()
    {
        keypadOpen = true;
        payphonePanel.SetActive(true);

        movementWasEnabled = playerMovement.enabled;
        mouseWasEnabled = mouseMovement.enabled;

        playerMovement.enabled = false;
        mouseMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ClearNumber();
    }

    public void CloseKeypad()
    {
        if (isCalling)
            return;

        keypadOpen = false;
        payphonePanel.SetActive(false);

        playerMovement.enabled = movementWasEnabled;
        mouseMovement.enabled = mouseWasEnabled;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void AddDigit(string digit)
    {
        if (isCalling || !keypadOpen)
            return;

        if (dialedNumber.Length < 7)
        {
            dialedNumber += digit;
            UpdateDisplay();
        }
    }

    public void ClearNumber()
    {
        if (isCalling)
            return;

        dialedNumber = "";
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (dialedNumber.Length == 0)
        {
            dialedNumberText.text = "--- ----";
        }
        else if (dialedNumber.Length > 3)
        {
            dialedNumberText.text =
                dialedNumber.Insert(3, "-");
        }
        else
        {
            dialedNumberText.text = dialedNumber;
        }
    }

    public void CallNumber()
    {
        if (isCalling || !keypadOpen)
            return;

        if (dialedNumber == SecretEndingProgress.PhoneNumber
            && SecretEndingProgress.NumberDiscovered)
        {
            dialedNumberText.text = "CALLING...";
            StartCoroutine(PhoneCallSequence());
        }
        else
        {
            dialedNumberText.text = "INVALID NUMBER";
            dialedNumber = "";
        }
    }

    IEnumerator PhoneCallSequence()
    {
        isCalling = true;

        phoneAudio.loop = false;
        phoneAudio.Play();

        yield return new WaitForSeconds(
            phoneAudio.clip.length
        );

        phoneAudio.Stop();

        dialedNumberText.text = "CONNECTED";

        yield return new WaitForSeconds(1.5f);

        payphonePanel.SetActive(false);
        keypadOpen = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SecretEndingProgress.SecretEndingUnlocked = true;

        dialogueManager.ShowDialogue(
            "We've been waiting for you. You're free to go."
        );

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(SecretEndingSequence());
    }

    IEnumerator SecretEndingSequence()
    {
        secretFadePanel.raycastTarget = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            secretFadePanel.color =
                new Color(0f, 0f, 0f, alpha);

            yield return null;
        }

        secretFadePanel.color = Color.black;

        yield return new WaitForSeconds(1f);

        secretEscapeTitle.SetActive(true);

        yield return new WaitForSeconds(1f);

        secretEndingSubtitle.SetActive(true);

        yield return new WaitForSeconds(1f);

        secretReturnButton.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToMainMenu()
    {
        SecretEndingProgress.ResetProgress();

        SceneManager.LoadScene(mainMenuScene);
    }
}
