using System;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField, Min(1)] int checkpointPoints = 100;
    // A set keeps only one entry for each checkpoint.
    private readonly HashSet<Checkpoint> awarded = new HashSet<Checkpoint>();
    public int Score { get; private set; }
    public event Action<int> ScoreChanged;

    public void AwardCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == null || awarded.Contains(checkpoint))
        {
            return;
        }

        awarded.Add(checkpoint);
        Score += checkpointPoints;
        if (ScoreChanged != null)
        {
            ScoreChanged.Invoke(Score);
        }
    }

    public void ResetScore()
    {
        awarded.Clear();
        Score = 0;
        if (ScoreChanged != null)
        {
            ScoreChanged.Invoke(Score);
        }
    }
}
