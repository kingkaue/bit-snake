using System;
using System.Collections.Generic;
using UnityEngine;

// Owns the player's Stats asset and routes upgrade application
// Fires per-stat events so listeners (e.g. Turret) can refresh their cached values
public class PlayerStatManager : MonoBehaviour
{
    // Per-stat events — subscribers call GetStat() in response to refresh their cached values
    public Action OnMoveSpeedUpgrade;
    public Action OnBulletSpeedUpgrade;
    public Action OnFireRateUpgrade;
    public Action OnBulletDamageUpgrade;
    public Action OnRangeUpgrade;
    public Action OnExpGainUpgrade;
    public static PlayerStatManager Instance { get; private set; }

    public Stats playerStats;

    [Header("Upgrades")] [SerializeField] private StatsUpgrade moveSpeedUpgrade;
    [SerializeField] private StatsUpgrade bulletSpeedUpgrade;
    [SerializeField] private StatsUpgrade fireRateUpgrade;
    [SerializeField] private StatsUpgrade bulletDamageUpgrade;
    [SerializeField] private StatsUpgrade rangeUpgrade;
    [SerializeField] private StatsUpgrade expGainUpgrade;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Clone the ScriptableObject so upgrades don't persist between play sessions
        playerStats = Instantiate(playerStats);
    }

    // Returns the runtime stats instance (not the original asset)
    public Stats GetPlayerStats()
    {
        return playerStats;
    }

    // Applies any upgrade dynamically
    // Fires the corresponding events based on what the upgrade modifies
    public void ApplyUpgrade(StatsUpgrade upgrade)
    {
        playerStats.UnlockUpgrade(upgrade);

        foreach (var statInfo in upgrade.upgradeToApply)
        {
            switch (statInfo.statType)
            {
                case Stat.moveSpeed: OnMoveSpeedUpgrade?.Invoke(); break;
                case Stat.bulletDamage: OnBulletDamageUpgrade?.Invoke(); break;
                case Stat.bulletSpeed: OnBulletSpeedUpgrade?.Invoke(); break;
                case Stat.fireRate: OnFireRateUpgrade?.Invoke(); break;
                case Stat.range: OnRangeUpgrade?.Invoke(); break;
                case Stat.expGain: OnExpGainUpgrade?.Invoke(); break;
            }
        }
    }
}