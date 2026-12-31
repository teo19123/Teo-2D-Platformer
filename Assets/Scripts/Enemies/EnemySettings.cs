using UnityEngine;

[CreateAssetMenu(menuName = "Platformer/Enemy Settings")]
public class EnemySettings : ScriptableObject
{
    [Header("Spawning")]
    [Tooltip("Seconds between attempts to spawn an enemy.")]
    [SerializeField, Min(0.1f)] private float spawnInterval = 5f;

    [Tooltip("Maximum number of active enemies. The pool holds five.")]
    [SerializeField, Range(1, 5)] private int maxEnemies = 5;

    [Header("Patrol Movement")]
    [Tooltip("Movement speed in world units per second.")]
    [SerializeField, Min(0f)] private float speed = 1.5f;

    [Tooltip("How far the enemy travels to each side of its spawn point.")]
    [SerializeField, Range(0f, 0.65f)] private float patrolDistance = 0.6f;

    // Other scripts can read these settings but cannot change them.
    public float SpawnInterval => spawnInterval;
    public int MaxEnemies => maxEnemies;
    public float Speed => speed;
    public float PatrolDistance => patrolDistance;
}
