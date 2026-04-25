using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button exitButton;


    void Start()
    {
        easyButton.onClick.AddListener(() => LoadGame("Easymode"));
        mediumButton.onClick.AddListener(() => LoadGame("Normalmode"));
        hardButton.onClick.AddListener(() => LoadGame("Hardmode"));
        exitButton.onClick.AddListener(() => LoadGame("SampleScene"));
    }

    void LoadGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
