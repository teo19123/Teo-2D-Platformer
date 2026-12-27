using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    private EnemyPool pool;
    protected EnemySettings settings;

    public void Spawn(EnemyPool owner, Transform point, EnemySettings options)
    {
        pool = owner;
        settings = options;
        transform.SetParent(point, false);
        transform.localPosition = Vector3.zero;
        gameObject.SetActive(true);
    }

    private void FixedUpdate()
    {
        Move();
    }

    protected abstract void Move();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameObject.activeSelf) return;

        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null)
        {
            // Return first because the last life can end the whole run.
            pool.ReturnEnemy(this);
            target.TakeDamage();
        }
    }
}
