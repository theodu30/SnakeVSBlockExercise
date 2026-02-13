using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    private Button playButton;
    private Button quitButton;

    private Label scoreLabel;
    private Label highscoreLabel;

    void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        playButton = root.Q<Button>("PlayButton");
        quitButton = root.Q<Button>("QuitButton");

        scoreLabel = root.Q<Label>("Score");
        highscoreLabel = root.Q<Label>("HighScore");
    }

    private void Start()
    {
        scoreLabel.text = PlayerPrefs.GetInt("__SCORE", 0).ToString();
        highscoreLabel.text = PlayerPrefs.GetInt("__HIGHSCORE", 0).ToString();
    }

    private void OnEnable()
    {
        playButton.clicked += PlayButton_clicked;
        quitButton.clicked += QuitButton_clicked;
    }

    private void OnDisable()
    {
        playButton.clicked -= PlayButton_clicked;
        quitButton.clicked -= QuitButton_clicked;
    }

    private void PlayButton_clicked()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void QuitButton_clicked()
    {
        Application.Quit();
    }
}
