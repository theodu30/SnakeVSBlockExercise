using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class HUDController : MonoBehaviour
{
    private Label scoreLabel;
    private VisualElement lose;
    private Button menuButton;

    private void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        scoreLabel = root.Q<Label>("Score");
        lose = root.Q<VisualElement>("Lose");
        menuButton = root.Q<Button>("MenuButton");

        lose.style.display = DisplayStyle.None;
        lose.style.visibility = Visibility.Hidden;
    }

    private void OnEnable()
    {
        menuButton.clicked += MenuButton_clicked;
        GlobalEvents.OnDeath += GlobalEvents_OnDeath;
        GlobalEvents.OnWin += GlobalEvents_OnWin;
        GlobalEvents.OnScoreUpdate += GlobalEvents_OnScoreUpdate;
    }

    private void OnDisable()
    {
        menuButton.clicked -= MenuButton_clicked;
        GlobalEvents.OnDeath -= GlobalEvents_OnDeath;
        GlobalEvents.OnWin -= GlobalEvents_OnWin;
        GlobalEvents.OnScoreUpdate -= GlobalEvents_OnScoreUpdate;
    }

    private void GlobalEvents_OnDeath(object sender, System.EventArgs args)
    {
        lose.style.display = DisplayStyle.Flex;
        lose.style.visibility = Visibility.Visible;
    }

    private void GlobalEvents_OnWin(object sender, EventArgs e)
    {
        lose.style.display = DisplayStyle.Flex;
        lose.style.visibility = Visibility.Visible;

        lose.Q<Label>().text = "You Win !";
    }

    private void GlobalEvents_OnScoreUpdate(object sender, int args)
    {
        scoreLabel.text = args.ToString();
    }

    private void MenuButton_clicked()
    {
        GlobalEvents.Invoke_OnQuit();
        SceneManager.LoadScene("MainMenu");
    }


}
