using System;
using UnityEngine;

public class GlobalEvents : MonoBehaviour
{
    public static int Score = 0;
    public static event EventHandler<int> OnScoreUpdate;
    public static void AddScore(int toAdd)
    {
        Score += toAdd;
        Invoke_OnScoreUpdate();
    }
    public static void Invoke_OnScoreUpdate()
    {
        OnScoreUpdate?.Invoke(null, Score);
    }

    public static void Invoke_OnQuit()
    {
        PlayerPrefs.SetInt("__SCORE", Score);

        int highScore = PlayerPrefs.GetInt("__HIGHSCORE", 0);

        if (Score > highScore)
        {
            PlayerPrefs.SetInt("__HIGHSCORE", Score);
        }
    }

    public static event EventHandler OnDeath;
    public static void Invoke_OnDeath()
    {
        OnDeath?.Invoke(null, EventArgs.Empty);
    }

    public static event EventHandler OnWin;
    public static void Invoke_OnWin()
    {
        OnWin?.Invoke(null, EventArgs.Empty);
    }
}
