using UnityEngine;

[CreateAssetMenu(menuName = "Platformer/Coin Settings")]
public class CoinSettings : ScriptableObject
{
    [Min(1)] public int pointsPerCoin = 10;
}
