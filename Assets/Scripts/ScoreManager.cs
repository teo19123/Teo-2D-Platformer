using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int Score { get; private set; }
    public event Action<int> ScoreChanged;

    public void AddPoints(int points)
    {
        Score += points;
        if (ScoreChanged != null)
        {
            ScoreChanged.Invoke(Score);
        }
    }

    public void ResetScore()
    {
        Score = 0;
        if (ScoreChanged != null)
        {
            ScoreChanged.Invoke(Score);
        }
    }
}
