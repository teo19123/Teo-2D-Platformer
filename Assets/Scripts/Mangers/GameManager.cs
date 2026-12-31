using System;
using UnityEngine;

public enum GameState { Start, Playing, GameOver, Victory }

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerRespawn player;
    [SerializeField] ScoreManager score;
    [SerializeField] LivesManager lives;
    [SerializeField] private LevelTimer timer;
    public GameState State { get; private set; }
    public event Action<GameState> StateChanged;

    // Listen for player events while this manager is active.
    void OnEnable()
    {
        player.Died += HandleDeath;
    }

    // Remove the listeners so enabling again cannot register them twice.
    void OnDisable()
    {
        player.Died -= HandleDeath;
    }

    void Start()
    {
        MainMenu();
    }

    public void MainMenu()
    {
        ResetRun(GameState.Start);
    }

    public void Play()
    {
        ResetRun(GameState.Playing);
    }

    void ResetRun(GameState next)
    {
        score.ResetScore();
        lives.ResetLives();
        player.ResetPlayer(next == GameState.Playing);
        timer.ResetTimer(next == GameState.Playing);
        State = next;
        if (StateChanged != null)
        {
            StateChanged.Invoke(State);
        }
    }

    void HandleDeath()
    {
        if (State != GameState.Playing)
        {
            return;
        }
        lives.LoseLife();

        if (lives.Remaining > 0)
        {
            player.Respawn();
        }
        else
        {
            timer.StopTimer(false);
            State = GameState.GameOver;
            if (StateChanged != null)
            {
                StateChanged.Invoke(State);
            }
        }
    }

    public void CompleteLevel()
    {
        if (State != GameState.Playing || player.IsDead) return;

        timer.StopTimer(true);
        player.Freeze();
        State = GameState.Victory;
        if (StateChanged != null)
        {
            StateChanged.Invoke(State);
        }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
