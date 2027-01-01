using UnityEngine;

public abstract class Hazard : MonoBehaviour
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

    protected virtual void Move()
    {
    }

    protected void FixedUpdate()
    {
        Move();
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        Hit(other);
    }

    protected abstract void Hit(Collider2D other);

    protected void DamagePlayer(Collider2D other)
    {
        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null && target.TakeDamage())
        {
            pool.ReturnEnemy(this);
        }
    }
}
