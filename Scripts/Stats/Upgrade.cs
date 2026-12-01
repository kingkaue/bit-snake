using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade", menuName = "Scriptable Objects/Upgrade")]

// Base class for all upgrade ScriptableObjects
// Holds display data and defines the apply contract
public abstract class Upgrade : ScriptableObject
{
    public string upgradeName;
    public string upgradeDescription;
    
    public abstract void ApplyUpgrade();
}