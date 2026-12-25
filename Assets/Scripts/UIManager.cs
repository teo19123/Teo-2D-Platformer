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
        startMenu.SetActive(state == GameState.Start);
        hud.SetActive(state == GameState.Playing);
        gameOverMenu.SetActive(state == GameState.GameOver);
        // Select the first button so the keyboard can control the menu.
        GameObject selectedButton = null;
        if (state == GameState.Start)
        {
            selectedButton = play.gameObject;
        }
        else if (state == GameState.GameOver)
        {
            results.text = $"Score: {score.Score}     /     Deaths: {lives.Deaths}";
            selectedButton = restart.gameObject;
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(selectedButton);
        }
    }
}
