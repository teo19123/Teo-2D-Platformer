using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private EnemyPool pool;
    [SerializeField] private EnemySettings settings;
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnPoints;
    private float timer;

    private void OnEnable()
    {
        game.StateChanged += ResetEnemies;
    }

    private void OnDisable()
    {
        game.StateChanged -= ResetEnemies;
    }

    private void ResetEnemies(GameState state)
    {
        timer = 0;
        pool.ReturnAll();
    }

    private void Update()
    {
        if (game.State != GameState.Playing || pool.ActiveCount >= settings.MaxEnemies)
        {
            return;
        }

        timer += Time.deltaTime;
        if (timer < settings.SpawnInterval) return;
        timer = 0;

        // An occupied point has an enemy as its child.
        for (int i = 0; i < spawnPoints.childCount; i++)
        {
            Transform point = spawnPoints.GetChild(i);
            if (point.childCount == 0 && Vector3.Distance(player.position, point.position) > 2f)
            {
                pool.Spawn(point, settings);
                return;
            }
        }
    }
}
