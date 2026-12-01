using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

// Singleton that generates the board walls and spawns the player
public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; private set; }

    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject snakeHead;
    [SerializeField] private Vector2 startingCorner;    // Top-left corner of the board
    [SerializeField] private int width = 50;
    [SerializeField] private int height = 40;
    [SerializeField] private float unitsFromPlayerSqr = 25f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        GenerateWalls();
    }

    private void Start()
    {
        Instantiate(snakeHead, GetStartingPosition(), Quaternion.identity);
    }

    // Builds the border walls around the perimeter
    private void GenerateWalls()
    {
        // Left and right walls
        for (int i = 0; i < height; i++)
        {
            // Left wall
            Vector2 pos = new Vector2(startingCorner.x, startingCorner.y - i);
            DisplayWall(pos);

            // Right wall
            pos = new Vector2(startingCorner.x + width, startingCorner.y - i);
            DisplayWall(pos);
        }

        // Top and bottom walls
        for (int i = 0; i < width; i++)
        {
            // Top wall
            Vector2 pos = new Vector2(startingCorner.x + i, startingCorner.y);
            DisplayWall(pos);

            // Bottom wall
            pos = new Vector2(startingCorner.x + i, startingCorner.y - (height - 1));
            DisplayWall(pos);
        }
    }

    // Spawns a wall tile at the given position and parents it to this object
    private void DisplayWall(Vector2 pos)
    {
        GameObject wall = Instantiate(wallPrefab);
        wall.transform.position = pos;
        wall.transform.parent = transform;
    }

    // Returns the center of the grid as the player's starting position
    public Vector2 GetStartingPosition()
    {
        Vector2 pos = new Vector2(startingCorner.x + (width / 2), startingCorner.y - (height / 2));
        return pos;
    }

    // Returns true if the position is inside the board
    public bool IsWithinBounds(Vector2 pos)
    {
        return pos.x > startingCorner.x &&
               pos.x < startingCorner.x + width &&
               pos.y < startingCorner.y &&
               pos.y > startingCorner.y - (height - 1);
    }

    // Returns true if the position overlaps with the player snake's head or any of its tail segments
    // Used in enemy spawning so it doesn't spawn enemies too close or on top of the player
    public bool IsOccupiedByPlayer(Vector3 pos)
    {
        if ((pos - PlayerSnakeMovement.Instance.transform.position).sqrMagnitude < unitsFromPlayerSqr)
            return true;

        foreach (var tailPos in PlayerSnakeMovement.Instance.GetTailPositions())
        {
            if (pos == tailPos)
                return true;
        }

        return false;
    }

    // Picks a random grid position that isn't occupied by the player
    public Vector2 GetValidSpawnPosition()
    {
        Vector2 spawnPos;
        do
        {
            float x = Mathf.Round(Random.Range(startingCorner.x + 1, startingCorner.x + width - 1));
            float y = Mathf.Round(Random.Range(startingCorner.y - (height - 2), startingCorner.y - 1));
            spawnPos = new Vector2(x, y);
        } while (IsOccupiedByPlayer(spawnPos));

        return spawnPos;
    }
}