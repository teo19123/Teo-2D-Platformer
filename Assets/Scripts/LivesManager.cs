using System;
using UnityEngine;

public class LivesManager : MonoBehaviour
{
    [SerializeField, Min(1)] int startingLives = 3;
    public int Remaining { get; private set; }
    public int Deaths
    {
        get
        {
            return startingLives - Remaining;
        }
    }

    public event Action<int> LivesChanged;

    public void ResetLives()
    {
        Remaining = startingLives;
        if (LivesChanged != null)
        {
            LivesChanged.Invoke(Remaining);
        }
    }

    public void LoseLife()
    {
        if (Remaining == 0)
        {
            return;
        }
        Remaining--;
        if (LivesChanged != null)
        {
            LivesChanged.Invoke(Remaining);
        }
    }
}
