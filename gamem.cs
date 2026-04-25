using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class gamem : MonoBehaviour
{
    [SerializeField]
    private Sprite bgImage;

    public List<Button> btns = new List<Button>();
    private Sprite[] puzzle;
    private List<Sprite> gamePuzzles = new List<Sprite>();

    private bool firstGuess, secondGuess;
    private int countGuesses, countCorrectGuesses, gameGuesses;
    private int firstGuessIndex, secondGuessIndex;
    private string firstGuessPuzzle, secondGuessPuzzle;

    [SerializeField]
    private GameObject gameOverPanel; // ✅ Game Over Panel

    void Awake()
    {
        LoadSprites();
    }

    void Start()
    {
        InitializeGame();
    }

    void LoadSprites()
    {
        puzzle = Resources.LoadAll<Sprite>("easymode"); // ✅ Load sprites from Resources/Sprite1

        if (puzzle.Length == 0)
        {
            Debug.LogError("❌ No sprites found! Make sure 'Sprite1' is in 'Resources' folder.");
        }
        else
        {
            Debug.Log($"✅ Loaded {puzzle.Length} sprites from 'Resources/Sprite1'");
            foreach (var sprite in puzzle)
            {
                Debug.Log($"Sprite: {sprite.name}");
            }
        }
    }

    void InitializeGame()
    {
        GetButtons();
        AddListeners();
        AddGamePuzzles();
        ShuffleGamePuzzles();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // ✅ Hide Game Over Panel at start

        gameGuesses = btns.Count / 2; // Total pairs
        countCorrectGuesses = 0;
    }

    void GetButtons()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("PuzzleButton");
        btns.Clear();

        foreach (GameObject obj in objects)
        {
            Button btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                btns.Add(btn);
                btn.image.sprite = bgImage; // Set default background
            }
        }

        if (btns.Count == 0)
        {
            Debug.LogError("❌ No buttons found! Make sure buttons have the 'PuzzleButton' tag.");
        }
    }

    void AddGamePuzzles()
    {
        gamePuzzles.Clear();
        int looper = Mathf.Min(btns.Count / 2, puzzle.Length); // Prevents out-of-bounds

        for (int i = 0; i < looper; i++)
        {
            gamePuzzles.Add(puzzle[i]);
            gamePuzzles.Add(puzzle[i]); // Duplicate for matching pairs
        }

        if (gamePuzzles.Count < btns.Count)
        {
            Debug.LogWarning("⚠️ Not enough puzzle images! Some buttons might be missing images.");
        }
    }

    void ShuffleGamePuzzles()
    {
        for (int i = 0; i < gamePuzzles.Count; i++)
        {
            int randomIndex = Random.Range(i, gamePuzzles.Count);
            (gamePuzzles[i], gamePuzzles[randomIndex]) = (gamePuzzles[randomIndex], gamePuzzles[i]);
        }
    }

    void AddListeners()
    {
        foreach (Button btn in btns)
        {
            btn.onClick.AddListener(() => PickAPuzzle());
        }
    }

    public void PickAPuzzle()
    {
        if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
        {
            Debug.LogWarning("⚠️ No button clicked or EventSystem is missing!");
            return;
        }

        if (!int.TryParse(EventSystem.current.currentSelectedGameObject.name, out int selectedIndex))
        {
            Debug.LogWarning("⚠️ Invalid button name! Name must be a number.");
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= btns.Count)
        {
            Debug.LogWarning("⚠️ Selected button index is out of range!");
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

            if (firstGuessPuzzle == secondGuessPuzzle)
            {
                countCorrectGuesses++;
                Debug.Log("🎉 The puzzles match!");

                StartCoroutine(HideMatchedButtons());

                if (countCorrectGuesses == gameGuesses) // ✅ All pairs found
                {
                    StartCoroutine(ShowGameOverPanel());
                }
            }
            else
            {
                Debug.Log("❌ The puzzles do not match.");
                StartCoroutine(ResetPuzzles());
            }
        }
    }

    IEnumerator HideMatchedButtons()
    {
        yield return new WaitForSeconds(0.5f);

        btns[firstGuessIndex].gameObject.SetActive(false);
        btns[secondGuessIndex].gameObject.SetActive(false);

        ResetGuesses();
    }

    IEnumerator ResetPuzzles()
    {
        yield return new WaitForSeconds(1f);

        btns[firstGuessIndex].image.sprite = bgImage;
        btns[secondGuessIndex].image.sprite = bgImage;

        ResetGuesses();
    }

    void ResetGuesses()
    {
        firstGuess = secondGuess = false;
    }

    IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(0.5f);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true); // ✅ Show Game Over Panel

        yield return new WaitForSeconds(2f);

        StartCoroutine(RestartGame());
    }

    IEnumerator RestartGame()
    {
        Debug.Log("🔄 Game Over! Restarting...");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // Hide for next game

        yield return new WaitForSeconds(1f);

        // Reset all button images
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
