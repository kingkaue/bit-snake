using System.Collections.Generic;
using UnityEngine;

// Handles player-controlled snake movement
public class PlayerSnakeMovement : BaseSnakeMovement
{
    public static PlayerSnakeMovement Instance { get; private set; }

    [Header("Input Management")]
    // Inputs are queued so fast inputs between steps aren't lost
    private Queue<Vector2> inputQueue = new Queue<Vector2>();

    private Vector2 lastQueuedDirection = Vector2.right;
    private const int MaxQueuedInputs = 2;
    [SerializeField] private LayerMask collisionLayers;

    private Stats playerStats;

    protected override void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        base.Awake();
    }

    // Initializes stats and subscribes to input, upgrade, and tail events
    private void OnEnable()
    {
        InitializeStats();

        PlayerInputManager.Instance.OnMove += OnMovement;
        PlayerStatManager.Instance.OnMoveSpeedUpgrade += ApplyMoveSpeedUpgrade;
        baseSnake.OnAddTail += AddTail;
    }

    // Unsubscribes from all events
    private void OnDisable()
    {
        PlayerInputManager.Instance.OnMove -= OnMovement;
        PlayerStatManager.Instance.OnMoveSpeedUpgrade -= ApplyMoveSpeedUpgrade;
        baseSnake.OnAddTail -= AddTail;
    }

    // Caches the player stats reference and sets the initial move speed
    private void InitializeStats()
    {
        playerStats = PlayerStatManager.Instance.GetPlayerStats();
        moveSpeed = playerStats.GetStat(Stat.moveSpeed);
    }

    // Validates and queues a new direction from player input
    // Ignores reversal and duplicate inputs
    private void OnMovement(Vector2 direction)
    {
        // Ignore if the input is opposite the current direction
        if (Vector2.Dot(direction, currentDirection) == -1)
        {
            return;
        }

        // Snap the input to the dominant axis
        Vector2 newDirection;
        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            newDirection = new Vector2(Mathf.Sign(direction.x), 0);
        else
            newDirection = new Vector2(0, Mathf.Sign(direction.y));

        // Ignore if the new direction reverses or duplicates the last queued input
        if (Vector2.Dot(newDirection, lastQueuedDirection) == -1) return;
        if (newDirection == lastQueuedDirection) return;

        if (inputQueue.Count < MaxQueuedInputs)
        {
            inputQueue.Enqueue(newDirection);
            lastQueuedDirection = newDirection;
        }
    }

    // Returns the next queued input, or holds the current direction if the queue is empty
    protected override Vector2 GetNextDirection()
    {
        if (inputQueue.Count > 0)
        {
            return inputQueue.Dequeue();
        }

        return currentDirection;
    }

    // Refreshes cached move speed from stats after an upgrade is applied
    private void ApplyMoveSpeedUpgrade()
    {
        moveSpeed = playerStats.GetStat(Stat.moveSpeed);
    }

    // Returns false if a collider on the collision layers occupies the cell
    protected override bool CanMoveTo(Vector2 nextPos)
    {
        return Physics2D.OverlapPoint(nextPos, collisionLayers) == null;
    }

    // Triggers lose state when player hits something
    protected override void OnMoveBlocked()
    {
        GlobalHelper.Instance.Lose();
    }
}