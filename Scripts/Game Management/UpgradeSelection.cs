using System.Collections.Generic;
using UnityEngine;


// Listens for level-up events, pauses the game, and gives the player 3 random upgrade choices
public class UpgradeSelection : MonoBehaviour
{
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private List<StatsUpgrade> upgradePool;
    [SerializeField] private List<UpgradeSelectionButton> upgradeButtons;

    // Hides the upgrade panel if it was active in the editor
    void Awake()
    {
        if (upgradePanel.activeSelf)
        {
            upgradePanel.SetActive(false);
        }
    }

    // Subscribes to level-up so the upgrade screen is shown when the player levels up
    void OnEnable()
    {
        PlayerLevelManager.Instance.OnLevelUp += TriggerUpgradeSelection;
    }
    
    private void OnDisable()
    {
        PlayerLevelManager.Instance.OnLevelUp -= TriggerUpgradeSelection;
    }

    // Pauses the game and shows three random upgrades for the player to choose from
    private void TriggerUpgradeSelection()
    {
        GlobalHelper.Instance.PauseGame();
        upgradePanel.SetActive(true);
        ShuffleUpgrades();
        InitializeButtons();
    }

    // Fisher-Yates shuffle — randomizes the upgrade pool
    private void ShuffleUpgrades()
    {
        for (int i = upgradePool.Count - 1; i > 0; i--)
        {
            int randomUnshuffledIndex = UnityEngine.Random.Range(0, i + 1);

            StatsUpgrade temp = upgradePool[i];
            upgradePool[i] = upgradePool[randomUnshuffledIndex];
            upgradePool[randomUnshuffledIndex] = temp;
        }
    }

    // Assigns the first 3 shuffled upgrades to the UI buttons
    private void InitializeButtons()
    {
        for (int i = 0; i < 3; i++)
        {
            StatsUpgrade upgrade = upgradePool[i];
            UpgradeSelectionButton button = upgradeButtons[i];
            button.SetUpgrade(upgrade);
            button.InitializeButton();
        }
    }
}

