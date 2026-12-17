using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ExplorationManager : MonoBehaviour
{
    [Header("Timer")]
    public float explorationTime = 60f;
    public TMP_Text timerText;

    [Header("Difficulty")]
    public float timeLostEveryTwoCorrect = 15f;
    public float minimumExplorationTime = 10f;

    [Header("Player Return")]
    public ReturnToTrain returnToTrain;

    [Header("Question Panels")]
    public GameObject yesNoPanel;
    public GameObject countPanel;

    [Header("Answer Input")]
    public TMP_InputField countInput;
    public TMP_Text inputErrorText;

    [Header("Fade")]
    public UnityEngine.UI.Image fadePanel;
    public float fadeDuration = 1f;
    public float resultDisplayTime = 1f;

    [Header("Vision Dimming")]
    public UnityEngine.UI.Image visionDimOverlay;

    [Range(0f, 1f)]
    public float dimAmountEveryTwoCorrect = 0.12f;

    [Range(0f, 1f)]
    public float maximumVisionDim = 0.6f;

    [Header("Audio")]
    public AudioSource trainHornAudio;
    public AudioSource questionMusicAudio;

    private bool hornPlayed = false;

    [Header("Scene Mode")]
    public bool studyStationMode = false;
    public string studyReturnSceneName = "station1+player";

    private float timeRemaining;
    private bool timerRunning = true;
    private bool questionActive = false;

    private void Start()
    {
        timeRemaining = explorationTime;

        if (GameSession.Instance != null)
        {
            int difficultyStages =
                GameSession.Instance.CorrectGuesses / 2;

            float timePenalty =
                difficultyStages * timeLostEveryTwoCorrect;

            timeRemaining = Mathf.Max(
                explorationTime - timePenalty,
                minimumExplorationTime
            );
        }

        if (!studyStationMode)
        {
            if (yesNoPanel != null)
            {
                yesNoPanel.SetActive(false);
            }

            if (countPanel != null)
            {
                countPanel.SetActive(false);
            }
        }

        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
        }

        UpdateVisionDimming();
        UpdateTimerText();

        if (fadePanel != null)
        {
            fadePanel.color = new Color(0f, 0f, 0f, 0f);
            fadePanel.raycastTarget = false;
        }
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;

            UpdateTimerText();
            TimeExpired();
            return;
        }

        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = "Time: " + seconds;
    }

    private void TimeExpired()
    {
        Debug.Log("Time expired. Returning player to train.");

        if (!hornPlayed)
        {
            hornPlayed = true;

            if (trainHornAudio != null)
            {
                trainHornAudio.Play();
            }
        }

        if (returnToTrain != null)
        {
            returnToTrain.BeginReturn();
        }
    }

    public void PlayerReachedTrain()
    {
        Debug.Log("Player reached the train.");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (timerText != null)
        {
            timerText.gameObject.SetActive(false);
        }

        if (studyStationMode)
        {
            StartCoroutine(FinishStudyStation());
            return;
        }

        StartQuestionMusic();

        if (yesNoPanel != null)
        {
            yesNoPanel.SetActive(true);
        }

        questionActive = true;
    }

    public void AnswerYes()
    {
        if (!questionActive)
            return;

        yesNoPanel.SetActive(false);
        countPanel.SetActive(true);

        if (inputErrorText != null)
        {
            inputErrorText.text = "";
        }

        countInput.text = "";
        countInput.ActivateInputField();
    }

    public void AnswerNo()
    {
        if (!questionActive)
            return;

        // Selecting No means the player's answer is zero.
        SubmitAnswer(0);
    }

    public void SubmitCount()
    {
        if (!int.TryParse(countInput.text, out int playerAnswer))
        {
            if (inputErrorText != null)
            {
                inputErrorText.text = "Please enter a whole number.";
            }

            return;
        }

        if (playerAnswer < 0)
        {
            if (inputErrorText != null)
            {
                inputErrorText.text = "The number cannot be negative.";
            }

            return;
        }

        SubmitAnswer(playerAnswer);
    }

    private void SubmitAnswer(int playerAnswer)
    {
        questionActive = false;
        countPanel.SetActive(false);
        yesNoPanel.SetActive(false);

        int actualAnswer = 0;

        if (AnomalyCounter.Instance != null)
        {
            actualAnswer = AnomalyCounter.Instance.AnomalyCount;
        }

        bool answerIsCorrect = playerAnswer == actualAnswer;

        bool hasWon = false;

        if (answerIsCorrect)
        {
            int correctGuessTotal =
                GameSession.Instance.AddCorrectGuess();

            hasWon =
                correctGuessTotal >=
                GameSession.Instance.CorrectGuessesNeeded;
        }

        Debug.Log(
            "Player answer: " + playerAnswer +
            " | Actual answer: " + actualAnswer +
            " | Correct: " + answerIsCorrect +
            " | Won: " + hasWon
        );

        StartCoroutine(ShowResultAndLoadScene(answerIsCorrect, hasWon));
    }

    private void UpdateVisionDimming()
    {
        if (visionDimOverlay == null)
            return;

        if (GameSession.Instance == null)
            return;

        int correctGuesses =
            GameSession.Instance.CorrectGuesses;

        int dimmingStages =
            correctGuesses / 2;

        float alpha =
            dimmingStages * dimAmountEveryTwoCorrect;

        alpha = Mathf.Clamp(alpha, 0f, maximumVisionDim);

        visionDimOverlay.color = new Color(
            0f,
            0f,
            0f,
            alpha
        );

        visionDimOverlay.raycastTarget = false;
    }

    private IEnumerator ShowResultAndLoadScene(bool answerIsCorrect, bool hasWon)
    {
        Color resultColor;

        string sceneToLoad;

        if (answerIsCorrect)
        {
            resultColor = Color.green;
        }
        else
        {
            resultColor = Color.red;
        }

        if (hasWon)
        {
            sceneToLoad = "EndingScene";
        }
        else
        {
            sceneToLoad = "station1+player";
        }

        yield return StartCoroutine(
            FadeToColor(resultColor)
        );

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(
            FadeColorToBlack(resultColor)
        );

        StopQuestionMusic();
        SceneManager.LoadScene(sceneToLoad);
    }

    private IEnumerator FadeToColor(Color targetColor)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            fadePanel.color = new Color(
                targetColor.r,
                targetColor.g,
                targetColor.b,
                alpha
            );

            yield return null;
        }

        fadePanel.color = new Color(
            targetColor.r,
            targetColor.g,
            targetColor.b,
            1f
        );
    }

    private IEnumerator FadeColorToBlack(Color startingColor)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            Color currentColor = Color.Lerp(
                startingColor,
                Color.black,
                progress
            );

            currentColor.a = 1f;
            fadePanel.color = currentColor;

            yield return null;
        }

        fadePanel.color = Color.black;
    }

    private IEnumerator FinishStudyStation()
    {
        yield return new WaitForSeconds(0.5f);

        if (fadePanel != null)
        {
            yield return StartCoroutine(FadeToBlack());
        }

        StopQuestionMusic();
        SceneManager.LoadScene(studyReturnSceneName);
    }

    private IEnumerator FadeToBlack()
    {
        float elapsed = 0f;

        fadePanel.raycastTarget = true;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            fadePanel.color = new Color(
                0f,
                0f,
                0f,
                alpha
            );

            yield return null;
        }

        fadePanel.color = Color.black;
    }

    private void StartQuestionMusic()
    {
        if (questionMusicAudio == null)
            return;

        questionMusicAudio.loop = true;

        if (!questionMusicAudio.isPlaying)
        {
            questionMusicAudio.Play();
        }
    }

    private void StopQuestionMusic()
    {
        if (questionMusicAudio != null)
        {
            questionMusicAudio.Stop();
        }
    }
}
