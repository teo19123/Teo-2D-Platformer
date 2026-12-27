using UnityEngine;

[CreateAssetMenu(menuName = "Platformer/Enemy Settings")]
public class EnemySettings : ScriptableObject
{
    [SerializeField, Min(0.1f)] private float spawnInterval = 5f;
    [SerializeField, Range(1, 5)] private int maxEnemies = 5;
    [SerializeField, Min(0)] private float speed = 1.5f;
    [SerializeField, Range(0, 0.65f)] private float patrolDistance = 0.6f;

    public float SpawnInterval { get { return spawnInterval; } }
    public int MaxEnemies { get { return maxEnemies; } }
    public float Speed { get { return speed; } }
    public float PatrolDistance { get { return patrolDistance; } }
}
