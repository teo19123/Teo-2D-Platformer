using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] ScoreManager score;
    [SerializeField] LivesManager lives;
    [SerializeField] GameObject startMenu;
    [SerializeField] GameObject hud;
    [SerializeField] GameObject gameOverMenu;
    [SerializeField] Button play;
    [SerializeField] Button quit;
    [SerializeField] Button restart;
    [SerializeField] Button mainMenu;
    [SerializeField] Text livesText;
    [SerializeField] Text deathCounter;
    [SerializeField] Text scoreText;
    [SerializeField] Text results;

    [SerializeField] private LevelTimer timer;
    [SerializeField] private Text clockText;
    [SerializeField] private Text bestText;
    [SerializeField] private GameObject victoryMenu;
    [SerializeField] private Text victoryTime;
    [SerializeField] private Text victoryStats;
    [SerializeField] private Button playAgain;
    [SerializeField] private Button victoryHome;

    void Update()
    {
        if (game.State == GameState.Playing)
        {
            clockText.text = LevelTimer.Format(timer.Elapsed);
        }
    }

    // Update the display when a value changes instead of checking every frame.
    void OnEnable()
    {
        game.StateChanged += Show;
        score.ScoreChanged += ShowScore;
        lives.LivesChanged += ShowLives;
        play.onClick.AddListener(game.Play);
        restart.onClick.AddListener(game.Play);
        quit.onClick.AddListener(game.Quit);
        mainMenu.onClick.AddListener(game.MainMenu);
        playAgain.onClick.AddListener(game.Play);
        victoryHome.onClick.AddListener(game.MainMenu);
    }

    void OnDisable()
    {
        game.StateChanged -= Show;
        score.ScoreChanged -= ShowScore;
        lives.LivesChanged -= ShowLives;
        play.onClick.RemoveListener(game.Play);
        restart.onClick.RemoveListener(game.Play);
        quit.onClick.RemoveListener(game.Quit);
        mainMenu.onClick.RemoveListener(game.MainMenu);
        playAgain.onClick.RemoveListener(game.Play);
        victoryHome.onClick.RemoveListener(game.MainMenu);
    }

    void ShowScore(int points)
    {
        scoreText.text = $"Score: {points}";
    }

    void ShowLives(int remaining)
    {
        livesText.text = $"Lives: {remaining}";
        deathCounter.text = $"Deaths: {lives.Deaths}";
    }

    void Show(GameState state)
    {
        victoryMenu.SetActive(state == GameState.Victory);
        startMenu.SetActive(state == GameState.Start);
        hud.SetActive(state == GameState.Playing);
        gameOverMenu.SetActive(state == GameState.GameOver);
        // Select the first button so the keyboard can control the menu.
        GameObject selectedButton = null;
        if (state == GameState.Start)
        {
            bestText.text = "Best time   --:--.--";
            if (timer.Best > 0)
            {
                bestText.text = "Best time   " + LevelTimer.Format(timer.Best);
            }
            selectedButton = play.gameObject;
        }
        else if (state == GameState.GameOver)
        {
            results.text = $"Score: {score.Score}     /     Deaths: {lives.Deaths}";
            selectedButton = restart.gameObject;
        }

        else if (state == GameState.Victory)
        {
            string bestLabel = "Best";
            if (timer.NewRecord) bestLabel = "New best";
            victoryTime.text = $"Time  {LevelTimer.Format(timer.Elapsed)}     {bestLabel}  {LevelTimer.Format(timer.Best)}";
            victoryStats.text = $"Score: {score.Score}     /     Deaths: {lives.Deaths}";
            selectedButton = playAgain.gameObject;
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(selectedButton);
        }
    }
}
