using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// Manages an enemy snake's health, segments, and lifecycle
public class EnemySnake : BaseSnake
{
    public Action<List<Vector3>> OnDeath;
    [SerializeField] private float healthPerSegment = 20f;
    [SerializeField] private float currentHealth;

    private EnemySnakeMovement enemyMovement;
    private List<EnemySnakeSegment> segments = new List<EnemySnakeSegment>();

    private IObjectPool<EnemySnake> snakePool;
    private IObjectPool<EnemySnakeSegment> segmentPool;
    public IObjectPool<EnemySnake> SnakePool { set => snakePool = value; }
    public IObjectPool<EnemySnakeSegment> SegmentPool { set => segmentPool = value; }

    // Guard flag to prevent double-release when multiple segments deal damage in the same frame
    private bool bIsDead = false;

    // Caches the movement component reference if not already assigned
    protected override void Awake()
    {
        base.Awake();
        if (enemyMovement == null)
        {
            enemyMovement = GetComponent<EnemySnakeMovement>();
        }
    }

    // Called by EnemySpawner after getting this snake from the pool
    // Spawns body segments and sets health
    public void Init(int size, int difficultyLevel)
    {
        bIsDead = false;
        currentHealth = size * healthPerSegment * (1 + 0.20f * difficultyLevel); // Increases health per segment by 20% per difficulty level

        // Init the head's own segment so it can take damage
        EnemySnakeSegment headSegment = GetComponent<EnemySnakeSegment>();
        if (headSegment != null)
            headSegment.Init(-1, this);

        for (int i = 0; i < size; i++)
        {
            EnemySnakeSegment segment = segmentPool.Get();
            segment.transform.position = transform.position;
            segment.Init(i, this);
            tails.Add(segment.gameObject);
            segments.Add(segment);
            Collider2D col = segment.GetComponent<Collider2D>();
            // Temporarily ignore head-segment collision so the snake doesn't immediately self-collide on spawn
            Physics2D.IgnoreCollision(headCollider, col, true);
            StartCoroutine(DelayCollision(col));
            OnAddTail?.Invoke(segment.gameObject);
        }
    }

    // Called when this snake is returned to the pool
    // Releases all segments and resets state
    public void Cleanup()
    {
        StopAllCoroutines();
        foreach (var segment in segments)
        {
            segmentPool.Release(segment);
        }
        segments.Clear();
        tails.Clear();
        enemyMovement.RemoveTails(0);
        currentHealth = 0;
    }

    // Reduces health and triggers death when it reaches zero
    // bIsDead guard prevents double-kills
    public void TakeDamage(float damage)
    {
        if (bIsDead) return;
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            bIsDead = true;
            Die();
        }
    }

    // Gets all segment positions for exp spawning, fires the death event, then returns to the pool
    public void Die()
    {
        List<Vector3> enemyPositions = new List<Vector3>();
        List<Vector3> enemyTailPositions = enemyMovement.GetTailPositions();

        foreach (var tail in enemyTailPositions)
        {
            enemyPositions.Add(tail);
        }
        enemyPositions.Add(this.transform.position);
        OnDeath?.Invoke(enemyPositions);

        snakePool.Release(this);
    }
}