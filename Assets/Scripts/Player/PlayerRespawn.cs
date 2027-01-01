using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(PlayerMovement), typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour, IDamageable
{
    [SerializeField] CinemachineCamera playerCamera;
    [SerializeField, Min(0)] float delay = 0.3f;
    [SerializeField, Min(0)] private float damageCooldown = 1.5f;
    private float protectedUntil;

    public event Action Died;
    public bool IsDead { get; private set; }
    public Vector3 SpawnPoint { get; private set; }
    Vector3 startPoint;
    Rigidbody2D body;
    PlayerMovement movement;
    PlayerInput input;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        input = GetComponent<PlayerInput>();
        startPoint = transform.position;
        SpawnPoint = startPoint;
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (IsDead || !body.simulated)
        {
            return;
        }
        SpawnPoint = checkpoint.transform.position;
    }

    public bool TakeDamage()
    {
        if (IsDead || !body.simulated || Time.time < protectedUntil)
        {
            return false;
        }

        Die();
        return true;
    }

    public void FallIntoPit()
    {
        if (IsDead || !body.simulated) return;

        // Even while protected, the player must be moved out of the pit.
        if (Time.time < protectedUntil)
        {
            Freeze();
            PlacePlayer(true);
            return;
        }

        Die();
    }

    public void Die()
    {
        if (IsDead || !body.simulated)
        {
            return;
        }
        IsDead = true;
        Freeze();
        // GameManager checks the lives left and decides whether to respawn.
        if (Died != null)
        {
            Died.Invoke();
        }
    }

    public void Freeze()
    {
        if (input != null)
        {
            input.DeactivateInput();
        }
        movement.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0;
        body.simulated = false;
    }

    public void ResetPlayer(bool playing)
    {
        // Cancel a pending respawn when returning to the menu.
        StopAllCoroutines();
        protectedUntil = 0f;
        Freeze();
        SpawnPoint = startPoint;
        movement.ResetRun();
        PlacePlayer(playing);
    }

    public void Respawn()
    {
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        protectedUntil = Time.time + damageCooldown;
        PlacePlayer(true);
    }

    void PlacePlayer(bool playing)
    {
        transform.position = SpawnPoint;
        body.position = SpawnPoint;
        if (playerCamera != null)
        {
            playerCamera.PreviousStateIsValid = false;
        }
        IsDead = false;
        if (!playing)
        {
            return;
        }

        body.simulated = true;
        movement.enabled = true;
        if (input != null)
        {
            input.ActivateInput();
        }
    }
}
