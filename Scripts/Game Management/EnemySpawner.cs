using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// Spawns enemy snakes at a regular interval using object pools for both snakes and their segments
public class EnemySpawner : MonoBehaviour
{
    [Header("Scaling Behavior")]
    [SerializeField] private int maxDifficultyLevel = 10;           // Max difficulty
    [SerializeField] private float difficultyInterval = 60f;        // Time per difficulty level (default to 60 sec)
    [SerializeField] private float spawnIntervalReduction = 0.5f;   // Time reduction for spawn interval per difficulty level
    [SerializeField] private float minSpawnInterval = 1f;           // Shortest time interval for enemy snakes to spawn
    [SerializeField] private int maxSizeIncrease = 1;               // Number of segments added to enemy snake per difficulty level
    private int difficultyLevel = 0;
    private float difficultyTimer = 0f;
    
    [Header("Initial Values")]
    [SerializeField] private float spawnInterval = 5f;              // Seconds between each enemy spawn
    [SerializeField] private int minSize = 2;                       // Minimum size of an enemy snake chain
    [SerializeField] private int maxSize = 5;                       // Maximum size of an enemy snake chain (increased with difficulty level)
    [SerializeField] private float expAmount = 10f;                 // Base amount of exp gven by an orb
    [SerializeField] private int scorePerSegment = 10;              // Score value of an enemy snake segment
    
    private float spawnTimer;
    
    [Header("Enemy Snake Pooling")]
    [SerializeField] private EnemySnake enemySnakePrefab;
    private IObjectPool<EnemySnake> snakePool;
    [SerializeField] private int snakePoolDefaultCapacity = 25;
    [SerializeField] private int snakePoolMaxSize = 100;
    
    [Header("Enemy Snake Segment Pooling")]
    [SerializeField] private EnemySnakeSegment enemySegmentPrefab;
    private IObjectPool<EnemySnakeSegment> segmentPool;
    [SerializeField] private int segmentPoolDefaultCapacity = 100;
    [SerializeField] private int segmentPoolMaxSize = 500;

    [Header("Exp Pooling")]
    [SerializeField] private Exp expPrefab;
    private IObjectPool<Exp> expPool;
    [SerializeField] private int expPoolDefaultCapacity = 100;
    [SerializeField] private int expPoolMaxSize = 500;

    // Initializes all three object pools (snakes, segments, exp orbs)
    void Awake()
    {
        snakePool = new ObjectPool<EnemySnake>(CreateEnemySnake, OnGetFromSnakePool, OnReleaseToSnakePool,
            OnDestroyedSnakePoolObject, true, snakePoolDefaultCapacity, snakePoolMaxSize);

        segmentPool = new ObjectPool<EnemySnakeSegment>(CreateEnemySegment, OnGetFromSegmentPool, OnReleaseToSegmentPool,
            OnDestroyedSegmentPoolObject, true, segmentPoolDefaultCapacity, segmentPoolMaxSize);

        expPool = new ObjectPool<Exp>(CreateExp, OnGetFromExpPool, OnReleaseToExpPool,
            OnDestroyedExpPoolObject, true, expPoolDefaultCapacity, expPoolMaxSize);
    }
    
    void Start()
    {
        spawnTimer = spawnInterval;
    }

    // Counts down the spawn and difficulty timers each frame
    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnEnemy();
        }

        // Stop increasing difficulty once the cap is reached
        if (difficultyLevel < maxDifficultyLevel)
        {
            difficultyTimer += Time.deltaTime;
            if (difficultyTimer >= difficultyInterval)
            {
                difficultyTimer = 0;
                difficultyLevel++;
            }
        }
    }

    // Spawns a new enemy snake at a random valid position with a random size
    void SpawnEnemy()
    {
        spawnTimer = Mathf.Max(minSpawnInterval, spawnInterval - spawnIntervalReduction * difficultyLevel);
        Vector2 spawnPos = BoardManager.Instance.GetValidSpawnPosition();
        EnemySnake snake = snakePool.Get();
        snake.transform.position = spawnPos;
        snake.Init(Random.Range(minSize, maxSize + maxSizeIncrease * difficultyLevel), difficultyLevel);
    }

    // --- Snake pool callbacks ---

    // Creates a new enemy snake and assigns its pool references
    private EnemySnake CreateEnemySnake()
    {
        EnemySnake enemySnake = Instantiate(enemySnakePrefab);
        enemySnake.SnakePool = snakePool;
        enemySnake.SegmentPool = segmentPool;
        return enemySnake;
    }

    // Subscribes to the death event and activates the snake when taken from the pool
    private void OnGetFromSnakePool(EnemySnake pooledObject)
    {
        pooledObject.OnDeath += SpawnExp;
        pooledObject.gameObject.SetActive(true);
    }

    // Unsubscribes from the death event, cleans up segments, and deactivates when returned to pool
    private void OnReleaseToSnakePool(EnemySnake pooledObject)
    {
        pooledObject.OnDeath -= SpawnExp;
        pooledObject.Cleanup();
        pooledObject.gameObject.SetActive(false);
    }

    // Destroys the snake GameObject when the pool itself is destroyed
    private void OnDestroyedSnakePoolObject(EnemySnake pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    // --- Segment pool callbacks ---

    // Creates a new segment and assigns its pool reference
    private EnemySnakeSegment CreateEnemySegment()
    {
        EnemySnakeSegment enemySegment = Instantiate(enemySegmentPrefab);
        enemySegment.SegmentPool = segmentPool;
        return enemySegment;
    }

    // Activates the segment when taken from the pool
    private void OnGetFromSegmentPool(EnemySnakeSegment pooledObject)
    {
        pooledObject.gameObject.SetActive(true);
    }

    // Deactivates the segment when returned to the pool
    private void OnReleaseToSegmentPool(EnemySnakeSegment pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }

    // Destroys the segment GameObject when the pool itself is destroyed
    private void OnDestroyedSegmentPoolObject(EnemySnakeSegment pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    // --- Exp pool callbacks ---

    // Creates a new exp orb and assigns its pool reference
    private Exp CreateExp()
    {
        Exp exp = Instantiate(expPrefab);
        exp.ExpPool = expPool;
        return exp;
    }

    // Resets the release guard and activates the exp orb when taken from the pool
    private void OnGetFromExpPool(Exp pooledObject)
    {
        pooledObject.SetIsReleased(false);
        pooledObject.gameObject.SetActive(true);
    }

    // Deactivates the exp orb when returned to the pool
    private void OnReleaseToExpPool(Exp pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }

    // Destroys the exp orb GameObject when the pool itself is destroyed
    private void OnDestroyedExpPoolObject(Exp pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    // Gives score and spawns an exp orb at each segment position
    // Score and exp given scales with snake size and difficulty level
    private void SpawnExp(List<Vector3> positions)
    {
        int score = positions.Count * scorePerSegment * (1 + difficultyLevel);
        ScoreManager.Instance.AddScore(score);

        foreach (var pos in positions)
        {
            Exp inst = expPool.Get();
            inst.transform.position = pos;
            inst.SetExpValue(expAmount * difficultyLevel + 1);
        }
    }
}