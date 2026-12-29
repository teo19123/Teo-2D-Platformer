using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] GameObject coinPrefab;
    private Queue<GameObject> availableCoins = new Queue<GameObject>();

    public void Prepare(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject coin = Instantiate(coinPrefab, transform);
            ReturnCoin(coin);
        }
    }

    public GameObject GetCoin()
    {
        // Replace collected coins only when starting a new run.
        if (availableCoins.Count == 0)
        {
            Prepare(1);
        }

        return availableCoins.Dequeue();
    }

    public void ReturnCoin(GameObject coin)
    {
        coin.SetActive(false);
        availableCoins.Enqueue(coin);
    }
}
