using System;
using UnityEngine;
using UnityEngine.UI;


// Tracks the player's level and EXP
// Fires OnLevelUp when a threshold is crossed
public class PlayerLevelManager : MonoBehaviour
{
    public static PlayerLevelManager Instance { get; private set; }
    public Action OnLevelUp;

    [SerializeField] private int level = 1;
    [SerializeField] private float nextLevelExpThreshold = 0;
    [SerializeField] private float currentExp = 0;
    [SerializeField] private float baseLevelExp = 5;    // Scales all EXP thresholds, higher = slower levelling
    [SerializeField] private Image expBar;
    private float expMultiplier = 1f;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Initializes the exp bar fill and the next level threshold
        expBar.fillAmount = 0;
        nextLevelExpThreshold = CalculateExpForNextLevel(level);
    }

    // Subscribes to exp gain upgrades so the multiplier stays current
    void OnEnable()
    {
        PlayerStatManager.Instance.OnExpGainUpgrade += UpdateExpMultiplier;
    }
    
    private void OnDisable()
    {
        PlayerStatManager.Instance.OnExpGainUpgrade -= UpdateExpMultiplier;
    }

    // Increments the level, recalculates the next threshold, and notifies listeners
    private void LevelUp()
    {
        level++;
        nextLevelExpThreshold = CalculateExpForNextLevel(level);
        OnLevelUp?.Invoke();
    }

    // Exp thresholds scale as level increases
    private float CalculateExpForNextLevel(int lvl)
    {
        return baseLevelExp * Mathf.Pow(lvl, 1.5f);
    }

    // Adds EXP and handles level-ups
    public void AddExp(float amount)
    {
        currentExp += amount * expMultiplier;
        while (currentExp >= nextLevelExpThreshold)
        {
            currentExp -= nextLevelExpThreshold;
            LevelUp();
        }

        expBar.fillAmount = currentExp / nextLevelExpThreshold;
    }

    // Recalculates the exp multiplier from the stats asset after an expGain upgrade is applied
    private void UpdateExpMultiplier()
    {
        // Divide by 100 to convert the stat value (e.g. 125) to a multiplier (1.25)
        expMultiplier = PlayerStatManager.Instance.GetPlayerStats().GetStat(Stat.expGain) / 100f;
    }
}