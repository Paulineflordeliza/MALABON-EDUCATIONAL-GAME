using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public AudioSource buttonClickSound; // Sound effect

    public Button homeButton;
    public Button exitButton;
    public Button picflipsButton;
    public Button factnCrapButton;
    public Button picflipexitButton;
    public Button picflipEasyButton;
    public Button picflipMediumButton;
    public Button picflipHardButton;
    public Button puzButton;
    public Button easyButton;
    public Button roughButton;
    public Button hardButton;
    public Button mixedButton;
    public Button backButton;
    public Button hbackButton;
    public Button mbackButton;
    public Button mibackButton;
    public Button fButton;
    public Button hobackButton;
    public Button mPuzzleButton;
    public Button peButton;
    public Button pesButton;
    public Button hebButton;
    public Button picflipb2Button;
    public Button picflipb1Button;
    public Button picflipb3Button;
    public Button puzMButton;
    public Button puzFButton;
    public Button puzHButton;
    public Button puzhButton;
    public Button hardsButton;
    public Button historyButton;
    public Button historymayorButton;
    public Button cuisinButton;
    public Button traditionButton;
    public Button historybackButton;
    public Button backmButton;
    public Button backfrontButton;
    public Button heritagehistoryButton;
    public Button historybButton;

    void Start()
    {
        // Assign button click listeners with sound
        AssignButton(homeButton, "Home");
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() =>
            {
                PlayButtonClickSound();
                QuitApplication();
            });
        }
        AssignButton(picflipsButton, "Picflip");
        AssignButton(factnCrapButton, "FactandCraptmenu");
        AssignButton(picflipexitButton, "Home");
        AssignButton(picflipEasyButton, "Easymode");
        AssignButton(picflipMediumButton, "Normalmode");
        AssignButton(picflipHardButton, "Hardmode");
        AssignButton(easyButton, "EasyModeScene");
        AssignButton(roughButton, "RoughModeScene");
        AssignButton(hardButton, "HardModeScene");
        AssignButton(mixedButton, "MixedModeScene");
        AssignButton(backButton, "FactandCraptmenu");
        AssignButton(mbackButton, "FactandCraptmenu");
        AssignButton(mibackButton, "FactandCraptmenu");
        AssignButton(fButton, "Home");
        AssignButton(hobackButton, "front");
        AssignButton(mPuzzleButton, "puzzle");
        AssignButton(peButton, "puzzle");
        AssignButton(pesButton, "puzzle");
        AssignButton(hebButton, "puzzle");
        AssignButton(puzButton, "home");
        AssignButton(picflipb1Button, "Picflip");
        AssignButton(picflipb2Button, "Picflip");
        AssignButton(picflipb3Button, "Picflip");
        AssignButton(puzMButton, "PuzzelMayor");
        AssignButton(puzFButton, "food");
        AssignButton(puzHButton, "heritage");
        AssignButton(historyButton, "Historymenu");
        AssignButton(hardsButton, "puzzle");
        AssignButton(historymayorButton, "malabonmayors");
        AssignButton(cuisinButton, "Food&History");
        AssignButton(traditionButton, "Tradition");
        AssignButton(historybackButton, "Home");
        AssignButton(backmButton, "Historymenu");
        AssignButton(backfrontButton, "front");
        AssignButton(heritagehistoryButton, "Heragehistory");
        AssignButton(historybButton, "history11");
    }

    void AssignButton(Button button, string sceneName)
    {
        if (button != null && button != exitButton)
        {
            button.onClick.AddListener(() =>
            {   
                PlayButtonClickSound();
                LoadGame(sceneName);
            });
        }
    }

    void PlayButtonClickSound()
    {
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }
    }

    void LoadGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    void QuitApplication()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop play mode in Unity Editor
        #elif UNITY_ANDROID
        AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call("finish"); // Close the app on Android
        #else
        Application.Quit(); // Quit application for other platforms
        #endif
    }
}
