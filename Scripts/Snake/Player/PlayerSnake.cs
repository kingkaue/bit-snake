using UnityEngine;

// Manages the player snake
public class PlayerSnake : BaseSnake
{
    public static PlayerSnake Instance { get; private set; }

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

    // Spawns the first tail segment so the player starts with a body
    private void Start()
    {
        AddTail();
    }

    // Subscribes to debug and level-up events so tail segments are added at the correct times
    private void OnEnable()
    {
        PlayerLevelManager.Instance.OnLevelUp += AddTail;
    }
    
    private void OnDisable()
    {
        PlayerLevelManager.Instance.OnLevelUp -= AddTail;
    }
}