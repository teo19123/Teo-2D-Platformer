using UnityEngine;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private GameManager game;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player = other.GetComponent<PlayerRespawn>();
        if (player != null && !player.IsDead)
        {
            game.CompleteLevel();
        }
    }
}
