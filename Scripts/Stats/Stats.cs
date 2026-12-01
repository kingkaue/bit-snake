using System.Collections.Generic;
using UnityEngine;

public enum Stat
{
    moveSpeed,
    bulletSpeed,
    fireRate,
    bulletDamage,
    range,
    expGain
}

[CreateAssetMenu(fileName = "New Stats", menuName = "Scriptable Objects/Stats")]

// ScriptableObject that stores a unit's base stats and adds applied upgrades at runtime
public class Stats : ScriptableObject
{
    public List<StatInfo> stats = new List<StatInfo>();
    public List<StatsUpgrade> appliedUpgrades = new List<StatsUpgrade>();

    // Returns the final value of a stat after all applied upgrades
    public float GetStat(Stat stat)
    {
        if (stats != null)
        {
            foreach (var s in stats)
            {
                if (s.statType == stat)
                {
                    return GetUpgradedValue(stat, s.statValue);
                }
            }
        }
        
        return 0;
    }

    public void UnlockUpgrade(StatsUpgrade upgrade)
    {
        appliedUpgrades.Add(upgrade);
    }

    // Walks all applied upgrades and stacks their effects onto the base value in order
    private float GetUpgradedValue(Stat stat, float baseValue)
    {
        foreach (var upgrade in appliedUpgrades)
        {
            if (!upgrade.upgradeToApply.Exists(x => x.statType == stat))
                continue;

            float amount = upgrade.upgradeToApply.Find(x => x.statType == stat).statValue;

            switch (upgrade.upgradeType)
            {
                case UpgradeType.flatAdditive:
                    baseValue += amount;
                    break;
                case UpgradeType.percentageAdditive:
                    baseValue += baseValue * (amount / 100f);
                    break;
                case UpgradeType.multiplicative:
                    baseValue *= (amount / 100f);
                    break;
            }
        }
        return baseValue;
    }

    public void ResetUpgrades()
    {
        appliedUpgrades.Clear();
    }
}
