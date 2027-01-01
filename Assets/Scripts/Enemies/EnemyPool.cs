using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private Hazard patrolPrefab;
    [SerializeField] private Hazard stationaryPrefab;
    private Queue<Hazard> available = new Queue<Hazard>();
    private List<Hazard> active = new List<Hazard>();

    public int ActiveCount { get { return active.Count; } }

    private void Awake()
    {
        for (int i = 0; i < 5; i++)
        {
            Hazard prefab = patrolPrefab;
            if (i == 1 || i == 3)
            {
                prefab = stationaryPrefab;
            }

            Hazard enemy = Instantiate(prefab, transform);
            enemy.gameObject.SetActive(false);
            available.Enqueue(enemy);
        }
    }

    public void Spawn(Transform point, EnemySettings settings)
    {
        if (available.Count == 0) return;

        Hazard enemy = available.Dequeue();
        active.Add(enemy);
        enemy.Spawn(this, point, settings);
    }

    public void ReturnEnemy(Hazard enemy)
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
