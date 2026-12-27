using UnityEngine;

public class PatrolEnemy : Enemy
{
    private int direction;

    private void OnEnable()
    {
        direction = 1;
    }

    protected override void Move()
    {
        // The spawn point is the centre of the patrol.
        Vector3 position = transform.localPosition;
        position.x += direction * settings.Speed * Time.fixedDeltaTime;
        float limit = settings.PatrolDistance;

        if (position.x >= limit || position.x <= -limit)
        {
            position.x = Mathf.Clamp(position.x, -limit, limit);
            direction = -direction;
        }

        transform.localPosition = position;
    }
}
