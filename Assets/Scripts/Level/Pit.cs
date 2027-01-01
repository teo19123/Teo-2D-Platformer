using UnityEngine;

public class Pit : Hazard
{
    protected override void Hit(Collider2D other)
    {
        PlayerRespawn player = other.GetComponent<PlayerRespawn>();
        if (player != null)
        {
            player.FallIntoPit();
        }
    }
}
