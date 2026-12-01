using UnityEngine;
using System.Collections.Generic;

public enum UpgradeType
{
    flatAdditive,
    percentageAdditive,
    multiplicative
}

[CreateAssetMenu(fileName = "StatsUpgrade", menuName = "Scriptable Objects/StatsUpgrade")]

// ScriptableObject upgrade that modifies stats
public class StatsUpgrade : Upgrade
{
    public List<Stats> unitsToUpgrade = new List<Stats>();  // Stats assets this upgrade will be applied to
    public List<StatInfo> upgradeToApply = new List<StatInfo>();  // Which stats to modify and by how much
    public UpgradeType upgradeType = UpgradeType.flatAdditive;

    // Unlocks this upgrade on all assigned Stats assets
    public override void ApplyUpgrade()
    {
        foreach (var unitToUpgrade in unitsToUpgrade)
        {
            unitToUpgrade.UnlockUpgrade(this);
        }
    }
}