using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] ScoreManager score;
    [SerializeField] CoinSettings settings;
    [SerializeField] ObjectPool pool;
    [SerializeField] Transform spawnPoints;

    private List<Coin> activeCoins = new List<Coin>();

    private void Awake()
    {
        pool.Prepare(spawnPoints.childCount);
    }

    private void OnEnable()
    {
        game.StateChanged += ResetCoins;
    }

    private void OnDisable()
    {
        game.StateChanged -= ResetCoins;
    }

    private void ResetCoins(GameState state)
    {
        foreach (Coin coin in activeCoins)
        {
            pool.ReturnCoin(coin.gameObject);
        }

        activeCoins.Clear();

        if (state != GameState.Playing)
        {
            return;
        }

        // Place all coins once when a new run starts.
        foreach (Transform point in spawnPoints)
        {
            GameObject item = pool.GetCoin();
            Coin coin = item.GetComponent<Coin>();
            coin.Place(this, point);
            activeCoins.Add(coin);
            item.SetActive(true);
        }
    }

    public void Collect(Coin coin)
    {
        if (game.State != GameState.Playing || !activeCoins.Contains(coin))
        {
            return;
        }

        activeCoins.Remove(coin);
        Destroy(coin.gameObject);
        score.AddPoints(settings.pointsPerCoin);
    }
}
