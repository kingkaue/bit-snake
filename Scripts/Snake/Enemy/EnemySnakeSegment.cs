using System;
using UnityEngine;
using UnityEngine.Pool;

// A single body segment of an enemy snake
// Handles taking damage when hit by a player projectile
public class EnemySnakeSegment : MonoBehaviour
{
    private int index;                          // Position of this segment in the snake's body
    private EnemySnake ownerSnake;
    private EnemySnakeMovement ownerMovement;

    private IObjectPool<EnemySnakeSegment> segmentPool;
    public IObjectPool<EnemySnakeSegment> SegmentPool { set => segmentPool = value; }
    public Vector2 Velocity;

    // Called after getting from pool to assign this segment to a snake
    public void Init(int i, EnemySnake owner)
    {
        index = i;
        ownerSnake = owner;
        ownerMovement = owner.GetComponent<EnemySnakeMovement>();
        if (ownerMovement)
        {
            Velocity = ownerMovement.Velocity;
        }
        else
        {
            Velocity = Vector2.zero;
        }
    }

    // Deals damage to the owner snake when hit by a player projectile
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerProjectile"))
        {
            Projectile projectile = other.GetComponent<Projectile>();
            float damage = projectile.Damage;
            projectile.OnHit();     // Release projectile before applying damage to avoid double-hit
            ownerSnake.TakeDamage(damage);
            Debug.Log(damage);
        }
    }
}