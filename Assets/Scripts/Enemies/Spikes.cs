using UnityEngine;

public class Spikes : Hazard
{
    protected override void Hit(Collider2D other)
    {
        DamagePlayer(other);
    }
}
