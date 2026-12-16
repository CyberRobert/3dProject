using UnityEngine;

public class TrashBinInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 2.5f;

    public InnerDialogueManager dialogueManager;
    public GameObject phoneNumberNote;
    public GameObject payphonePanel;

    void Start()
    {
        phoneNumberNote.SetActive(false);
    }

    void Update()
    {
        if (SecretEndingProgress.SecretEndingUnlocked)
            return;

        if (payphonePanel != null && payphonePanel.activeSelf)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (phoneNumberNote.activeSelf)
            {
                SecretEndingProgress.NoteClosedFrame =
                    Time.frameCount;

                phoneNumberNote.SetActive(false);
                return;
            }

            if (playerCamera == null)
                return;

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
                    SearchTrashBin();
                }
            }
        }
    }

    void SearchTrashBin()
    {
        if (SecretEndingProgress.NumberDiscovered)
        {
            phoneNumberNote.SetActive(true);
            return;
        }

        SecretEndingProgress.SearchCount++;

        switch (SecretEndingProgress.SearchCount)
        {
            case 1:
                dialogueManager.ShowDialogue(
                    "Nothing useful."
                );
                break;

            case 2:
                dialogueManager.ShowDialogue(
                    "There's something underneath."
                );
                break;

            case 3:
                SecretEndingProgress.NumberDiscovered = true;

                dialogueManager.ShowDialogue(
                    "What's this? A phone number..."
                );

                phoneNumberNote.SetActive(true);
                break;
        }
    }
}
