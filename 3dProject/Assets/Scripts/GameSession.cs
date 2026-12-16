using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Win Condition")]
    [SerializeField]
    private int correctGuessesNeeded = 5;

    public int CorrectGuesses { get; private set; }

    public int CorrectGuessesNeeded
    {
        get { return correctGuessesNeeded; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int AddCorrectGuess()
    {
        CorrectGuesses++;

        Debug.Log(
            "Correct guesses: " +
            CorrectGuesses +
            "/" +
            correctGuessesNeeded
        );

        return CorrectGuesses;
    }

    public void ResetGame()
    {
        CorrectGuesses = 0;
    }
}