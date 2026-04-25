using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private PuzzlePiece[] puzzlePieces;
    public Text winText;
    public Button winButton;
    public Button shuffleButton;
    public string nextSceneName = "NextScene";
    public AudioSource winSound;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        puzzlePieces = FindObjectsOfType<PuzzlePiece>();

        if (winText != null) winText.gameObject.SetActive(false);
        else Debug.LogError("❌ WinText is not assigned!");

        if (winButton != null)
        {
            winButton.gameObject.SetActive(false);
            winButton.onClick.AddListener(LoadNextScene);
        }
        else Debug.LogError("❌ WinButton is not assigned!");

        if (shuffleButton != null)
            shuffleButton.onClick.AddListener(ShufflePuzzle);
        else Debug.LogError("❌ ShuffleButton is not assigned!");

        if (winSound == null) Debug.LogError("❌ Win sound is not assigned!");
    }

    public void CheckWinCondition()
    {
        foreach (PuzzlePiece piece in puzzlePieces)
        {
            if (!piece.IsCorrectlyRotated()) return;
        }

        Debug.Log("🎉 You Win!");

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "You Win!";
        }

        if (winButton != null) winButton.gameObject.SetActive(true);
        if (winSound != null) winSound.Play();
    }

    public void LoadNextScene()
    {
        if (SceneManager.GetSceneByName(nextSceneName) != null)
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogError($"❌ Scene '{nextSceneName}' not found! Add it in Build Settings.");
    }

    public void ShufflePuzzle()
    {
        Debug.Log("🔀 Shuffling the puzzle...");

        foreach (PuzzlePiece piece in puzzlePieces)
        {
            int randomRotations = Random.Range(0, 4); // Rotate 0-3 times (90° increments)
            piece.transform.Rotate(0, 0, randomRotations * 90);
        }
    }
}
