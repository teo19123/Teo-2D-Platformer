using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    private const string BestKey = "GameScene.BestCentiseconds";
    private bool running;
    private double startTime;
    private int finalTime;

    public int Best { get; private set; }
    public bool NewRecord { get; private set; }

    public void ResetTimer(bool playing)
    {
        Best = PlayerPrefs.GetInt(BestKey, 0);
        NewRecord = false;
        finalTime = 0;
        startTime = Time.timeAsDouble;
        running = playing;
    }

    // The clock and saved record both use hundredths of a second.
    public int Elapsed
    {
        get
        {
            if (!running)
            {
                return finalTime;
            }

            double seconds = Time.timeAsDouble - startTime;
            return (int)(seconds * 100);
        }
    }

    public void StopTimer(bool completed)
    {
        if (!running)
        {
            return;
        }

        // Freeze the clock. Zero means there is no saved record yet.
        finalTime = Mathf.Max(1, Elapsed);
        running = false;

        if (completed)
        {
            CheckBestTime();
        }
    }

    private void CheckBestTime()
    {
        bool firstWin = Best == 0;
        bool fasterTime = finalTime < Best;

        if (firstWin || fasterTime)
        {
            Best = finalTime;
            NewRecord = true;
            PlayerPrefs.SetInt(BestKey, Best);
            PlayerPrefs.Save();
        }
    }

    // For example, 7542 hundredths displays as 01:15.42.
    public static string Format(int time)
    {
        int totalSeconds = time / 100;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        int hundredths = time % 100;
        return $"{minutes:00}:{seconds:00}.{hundredths:00}";
    }
}
