using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class gamem2 : MonoBehaviour
{
    [SerializeField] private Sprite bgImage;
    public List<Button> btns = new List<Button>();
    public Sprite[] puzzle;
    public List<Sprite> gamePuzzles = new List<Sprite>();

    private bool firstGuess, secondGuess;
    private int countGuesses;
    private int countCorrectGuesses;
    private int gameGuesses;
    private int firstGuessIndex, secondGuessIndex;
    private string firstGuessPuzzle, secondGuessPuzzle;
    [SerializeField] private GameObject gameOverPanel;

    void Awake()
    {
        puzzle = Resources.LoadAll<Sprite>("hardmode");
        if (puzzle == null || puzzle.Length == 0)
        {
            Debug.LogError("No sprites found in Resources/Sprite! Ensure sprites are added.");
        }
    }

    void Start()
    {
        InitializeGame();
    }

    void InitializeGame()
    {
        GetButton();
        AddListener();
        AddGamePuzzles();
        ShuffleGamePuzzles();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        gameGuesses = btns.Count / 2;
        countCorrectGuesses = 0;
    }

    void GetButton()
    {
        btns.Clear();
        GameObject[] objects = GameObject.FindGameObjectsWithTag("PuzzleButton");
        foreach (GameObject obj in objects)
        {
            Button btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                btns.Add(btn);
                btn.image.sprite = bgImage;
            }
        }
    }

    void AddGamePuzzles()
    {
        gamePuzzles.Clear();
        int looper = btns.Count / 2;

        if (puzzle.Length < looper)
        {
            Debug.LogError($"Not enough sprites! Needed: {looper}, Available: {puzzle.Length}");
            return;
        }

        for (int i = 0; i < looper; i++)
        {
            gamePuzzles.Add(puzzle[i]);
            gamePuzzles.Add(puzzle[i]);
        }
    }

    void ShuffleGamePuzzles()
    {
        for (int i = 0; i < gamePuzzles.Count; i++)
        {
            Sprite temp = gamePuzzles[i];
            int randomIndex = Random.Range(i, gamePuzzles.Count);
            gamePuzzles[i] = gamePuzzles[randomIndex];
            gamePuzzles[randomIndex] = temp;
        }
    }

    void AddListener()
    {
        foreach (Button btn in btns)
        {
            btn.onClick.AddListener(() => PickAPuzzle());
        }
    }

    public void PickAPuzzle()
    {
        if (EventSystem.current?.currentSelectedGameObject == null)
        {
            Debug.LogWarning("No button clicked or EventSystem is missing!");
            return;
        }

        if (!int.TryParse(EventSystem.current.currentSelectedGameObject.name, out int selectedIndex) || selectedIndex < 0 || selectedIndex >= btns.Count)
        {
            Debug.LogWarning("Invalid button index!");
            return;
        }

        if (!firstGuess)
        {
            firstGuess = true;
            firstGuessIndex = selectedIndex;
            firstGuessPuzzle = gamePuzzles[firstGuessIndex].name;
            btns[firstGuessIndex].image.sprite = gamePuzzles[firstGuessIndex];
        }
        else if (!secondGuess)
        {
            secondGuess = true;
            secondGuessIndex = selectedIndex;
            secondGuessPuzzle = gamePuzzles[secondGuessIndex].name;
            btns[secondGuessIndex].image.sprite = gamePuzzles[secondGuessIndex];

            countGuesses++;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(0.5f);
        if (firstGuessPuzzle == secondGuessPuzzle)
        {
            countCorrectGuesses++;
            Debug.Log("The puzzles match!");
            btns[firstGuessIndex].gameObject.SetActive(false);
            btns[secondGuessIndex].gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("The puzzles do not match.");
            btns[firstGuessIndex].image.sprite = bgImage;
            btns[secondGuessIndex].image.sprite = bgImage;
        }
        ResetGuesses();

        if (countCorrectGuesses == gameGuesses)
        {
            StartCoroutine(ShowGameOverPanel());
        }
    }

    void ResetGuesses()
    {
        firstGuess = secondGuess = false;
    }

    IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(0.5f);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        StartCoroutine(RestartGame());
    }

    IEnumerator RestartGame()
    {
        Debug.Log("Game Over! Restarting...");
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        yield return new WaitForSeconds(1f);

        foreach (Button btn in btns)
        {
            btn.image.sprite = bgImage;
            btn.onClick.RemoveAllListeners();
            btn.gameObject.SetActive(true);
        }

        btns.Clear();
        gamePuzzles.Clear();
        InitializeGame();
    }
}
