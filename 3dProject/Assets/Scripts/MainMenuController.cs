
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public TrainMovement trainMovement;
    public Transform leftDoor;
    public Transform rightDoor;

    public AudioSource doorAudio;

    public Transform mainCamera;
    public Transform cameraDestination;
    public Image fadePanel;
    public float fadeDuration = 2f;

    public float doorSpeed = 0.5f;
    public float doorDistance = 1f;
    public float cameraSpeed = 2f;

    private bool gameStarting = false;

    public void StartGame()
    {
        if (gameStarting)
            return;

        gameStarting = true;

        // Reset progress for a new game.
        SecretEndingProgress.ResetProgress();
        OpeningDialogue.ResetDialogue();

        GetComponent<Canvas>().enabled = false;

        trainMovement.StopTrain();

        StartCoroutine(OpenTrainDoors());
    }

    IEnumerator OpenTrainDoors()
    {
        yield return new WaitUntil(
            () => trainMovement.IsStopped);

        yield return new WaitForSeconds(1f);

        Vector3 leftTarget = leftDoor.localPosition
            + Vector3.left * doorDistance;

        Vector3 rightTarget = rightDoor.localPosition
            + Vector3.right * doorDistance;

        // Play the door-opening sound.
        if (doorAudio != null)
        {
            doorAudio.Play();
            yield return new WaitForSeconds(0.7f);
        }

        while (leftDoor.localPosition != leftTarget ||
               rightDoor.localPosition != rightTarget)
        {
            leftDoor.localPosition = Vector3.MoveTowards(
                leftDoor.localPosition,
                leftTarget,
                doorSpeed * Time.deltaTime);

            rightDoor.localPosition = Vector3.MoveTowards(
                rightDoor.localPosition,
                rightTarget,
                doorSpeed * Time.deltaTime);

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(MoveCamera());
    }

    IEnumerator MoveCamera()
    {
        Vector3 boardingPoint = new Vector3(
            cameraDestination.position.x,
            cameraDestination.position.y,
            -3.5f);

        yield return StartCoroutine(MoveTo(boardingPoint));

        yield return StartCoroutine(
            MoveTo(cameraDestination.position));

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(FadeToBlack());

        SceneManager.LoadScene("station1+player");
    }

    IEnumerator FadeToBlack()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / fadeDuration);

            fadePanel.color = new Color(0, 0, 0, alpha);

            yield return null;
        }

        fadePanel.color = Color.black;
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(
            mainCamera.position, target) > 0.01f)
        {
            mainCamera.position = Vector3.MoveTowards(
                mainCamera.position,
                target,
                cameraSpeed * Time.deltaTime);

            mainCamera.rotation = Quaternion.RotateTowards(
                mainCamera.rotation,
                cameraDestination.rotation,
                45f * Time.deltaTime);

            yield return null;
        }

        mainCamera.position = target;
    }

    public void OpenOptions()
    {
        Debug.Log("Options clicked");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game clicked");
        Application.Quit();
    }
}
