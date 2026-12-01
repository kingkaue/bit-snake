using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

// Controls enemy snake movement with a random AI that avoids walls
public class EnemySnakeMovement : BaseSnakeMovement
{
    private float turnChance = 0.3f;    // Chance of turning on a step
    private BoardManager boardManager;
    private Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
    [SerializeField] private LayerMask collisionLayers;     
    [SerializeField] private LayerMask avoidLayers;

    protected override void Awake()
    {
        base.Awake();
        boardManager = BoardManager.Instance;
    }

    // Subscribes to the add tail event so new segments are registered in the movement chain
    private void OnEnable()
    {
        baseSnake.OnAddTail += AddTail;
    }
    
    private void OnDisable()
    {
        baseSnake.OnAddTail -= AddTail;
    }

    // Picks the next direction
    // Prefers going straight, turns randomly, and avoids obstacles on avoidLayers
    protected override Vector2 GetNextDirection()
    {
        Vector2 reverse = -currentDirection;

        // Build a list of all directions except the immediate reverse
        List<Vector2> candidates = new List<Vector2>();
        foreach (var dir in directions)
        {
            if (dir != reverse)
                candidates.Add(dir);
        }

        // Prefer going straight by moving the current direction to the front of the list
        if (Random.value > turnChance)
        {
            candidates.Remove(currentDirection);
            candidates.Insert(0, currentDirection);
        }

        // Return the first candidate with no obstacle on avoidLayers (walls + other enemies)
        foreach (var dir in candidates)
        {
            if (Physics2D.OverlapPoint(rb.position + dir, avoidLayers) == null)
                return dir;
        }

        return currentDirection;
    }

    // Removes all tail rigidbodies from the given index onward (used during Cleanup)
    public void RemoveTails(int index)
    {
        tailRbs.RemoveRange(index, tailRbs.Count - index);
    }

    // Kills the enemy if it walked into the player
    protected override void OnMoveBlocked()
    {
        Vector2 nextPos = rb.position + currentDirection;
        Collider2D hit = Physics2D.OverlapPoint(nextPos, collisionLayers);
        if (hit != null && hit.tag == "Player")
        {
            EnemySnake snake = (EnemySnake)baseSnake;
            snake.Die();
        }
    }
}