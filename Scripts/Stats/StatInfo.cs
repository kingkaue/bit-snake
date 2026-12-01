using UnityEngine;

// Data container pairing a stat type with its value
// Used in Stats and StatsUpgrade asset lists
[System.Serializable]
public class StatInfo
{
    public Stat statType;
    public float statValue;
}