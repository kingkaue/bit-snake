using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Shared base class for snake movement
// Handles the step-based grid movement and tail chain logic
public abstract class BaseSnakeMovement : MonoBehaviour
{
    public event Action OnMove;     // Fired every time the snake takes a step, used in PlayerSnake to check for enemies in range

    [Header("References")]
    [SerializeField] protected BaseSnake baseSnake;
    [SerializeField] protected Rigidbody2D rb;

    [Header("Stats")]
    protected Vector2 currentDirection = Vector2.right;
    [SerializeField] protected float moveSpeed = 2f;
    protected float moveTimer = 0.0f;
    protected Vector3 previousPosition;
    protected List<Rigidbody2D> tailRbs = new List<Rigidbody2D>();

    // Velocity used by the turret for lead calculation
    public Vector2 Velocity => currentDirection * moveSpeed;

    // Subclasses define how the next direction is chosen
    protected abstract Vector2 GetNextDirection();
    protected virtual bool CanMoveTo(Vector2 nextPos) => true;
    protected virtual void OnMoveBlocked() { }

    protected virtual void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (baseSnake == null)
        {
            baseSnake = GetComponent<BaseSnake>();
        }
    }

    private void FixedUpdate()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= (1 / moveSpeed))
        {
            moveTimer = 0f;
            currentDirection = GetNextDirection();
            previousPosition = rb.position;
            Vector2 nextPos = rb.position + currentDirection;
            if (!CanMoveTo(nextPos))
            {
                OnMoveBlocked();
                return;
            }
            rb.MovePosition(nextPos);
            HandleTailMovement();
            OnMove?.Invoke();
        }
    }

    // Cycles the last tail segment to the front of the chain
    private void HandleTailMovement()
    {
        if (tailRbs.Count == 0) return;
        
        tailRbs.Last().MovePosition(previousPosition);
        tailRbs.Insert(0, tailRbs.Last());
        tailRbs.RemoveAt(tailRbs.Count - 1);
    }

    // Adds a new tail segment's rigidbody to the end of the chain
    protected void AddTail(GameObject tail)
    {
        Rigidbody2D tailRb = tail.GetComponent<Rigidbody2D>();
        // Move new segments to the position of the current last segment
        tailRb.MovePosition(tailRbs.Count > 0
            ? tailRbs[tailRbs.Count - 1].position
            : previousPosition);
        tailRbs.Add(tailRb);
    }

    public List<Vector3> GetTailPositions()
    {
        List<Vector3> tailPositions = new List<Vector3>();
        foreach (var tail in tailRbs)
        {
            tailPositions.Add(tail.transform.position);
        }

        return tailPositions;
    }
}
