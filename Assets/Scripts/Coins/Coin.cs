using UnityEngine;

public class Coin : MonoBehaviour
{
    private CoinSpawner spawner;

    public void Place(CoinSpawner owner, Transform point)
    {
        spawner = owner;
        transform.position = point.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player = other.GetComponent<PlayerRespawn>();
        if (player != null && !player.IsDead && spawner != null)
        {
            spawner.Collect(this);
        }
    }
}
