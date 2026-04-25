using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string questionText;
        public bool isFact;
    }

    public Text questionText;
    public Text scoreText;
    public Text feedbackText;
    public List<Question> allQuestions;
    private List<Question> selectedQuestions;
    public int currentQuestionIndex = 0;
    public int score = 0;

    public GameObject star1, star2, star3;

    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip gameOverMusic;  // 🎵 Add this for game-over music

    private AudioSource audioSource;

    void Start()
    {
        // Get or add AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Initialize the quiz
        ResetGame();
    }

    public void ChooseFact() { CheckAnswer(true); }
    public void ChooseCrap() { CheckAnswer(false); }

    void CheckAnswer(bool playerChoice)
    {
        if (currentQuestionIndex < selectedQuestions.Count)
        {
            if (playerChoice == selectedQuestions[currentQuestionIndex].isFact)
            {
                feedbackText.text = "Correct! ✅";
                feedbackText.color = Color.green;
                score++;
                UpdateScoreUI();
                PlaySound(correctSound);
            }
            else
            {
                feedbackText.text = "Wrong! ❌";
                feedbackText.color = Color.red;
                PlaySound(wrongSound);
            }

            currentQuestionIndex++;
            Invoke("DisplayQuestion", 1.5f);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void DisplayQuestion()
    {
        if (currentQuestionIndex < selectedQuestions.Count)
        {
            questionText.text = selectedQuestions[currentQuestionIndex].questionText;
            feedbackText.text = "";
        }
        else
        {
            ShowStars(); 
            questionText.text = "Game Over! Score: " + score;
            feedbackText.text = "";
            
            PlayGameOverMusic(); // 🎵 Play music when game is over
        }
    }

    void PlayGameOverMusic()
    {
        if (gameOverMusic != null)
        {
            audioSource.Stop();  // Stop any playing sounds
            audioSource.clip = gameOverMusic;
            audioSource.loop = false; // Play once
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("Game over music is missing!");
        }
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }

    void ShowStars()
    {
        if (score >= selectedQuestions.Count * 0.8f)
        {
            star1.SetActive(true);
            star2.SetActive(true);
            star3.SetActive(true);
        }
        else if (score >= selectedQuestions.Count * 0.5f)
        {
            star1.SetActive(true);
            star2.SetActive(true);
        }
        else if (score > 0)
        {
            star1.SetActive(true);
        }

        Invoke("ResetGame", 3f);
    }

    void ResetGame()
    {
        score = 0;
        currentQuestionIndex = 0;
        selectedQuestions = new List<Question>(allQuestions);

        star1.SetActive(false);
        star2.SetActive(false);
        star3.SetActive(false);

        UpdateScoreUI();
        DisplayQuestion();
    }
}
