using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private Enemy patrolPrefab;
    [SerializeField] private Enemy stationaryPrefab;
    private Queue<Enemy> available = new Queue<Enemy>();
    private List<Enemy> active = new List<Enemy>();

    public int ActiveCount { get { return active.Count; } }

    private void Awake()
    {
        for (int i = 0; i < 5; i++)
        {
            Enemy prefab = patrolPrefab;
            if (i == 1 || i == 3)
            {
                prefab = stationaryPrefab;
            }

            Enemy enemy = Instantiate(prefab, transform);
            enemy.gameObject.SetActive(false);
            available.Enqueue(enemy);
        }
    }

    public void Spawn(Transform point, EnemySettings settings)
    {
        if (available.Count == 0) return;

        Enemy enemy = available.Dequeue();
        active.Add(enemy);
        enemy.Spawn(this, point, settings);
    }

    public void ReturnEnemy(Enemy enemy)
    {
        if (!active.Remove(enemy)) return;

        enemy.gameObject.SetActive(false);
        enemy.transform.SetParent(transform, false);
        available.Enqueue(enemy);
    }

    public void ReturnAll()
    {
        while (active.Count > 0)
        {
            ReturnEnemy(active[0]);
        }
    }
}
