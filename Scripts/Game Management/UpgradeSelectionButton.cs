using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI button representing one upgrade choice
// Populated by UpgradeSelection and applies the upgrade on click
public class UpgradeSelectionButton : MonoBehaviour
{
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private TextMeshProUGUI upgradeName;
    [SerializeField] private TextMeshProUGUI upgradeDescription;
    private StatsUpgrade upgrade;

    // Populates the button's text and image from the assigned upgrade asset
    public void InitializeButton()
    {
        upgradeName.text = upgrade.upgradeName;
        upgradeDescription.text = upgrade.upgradeDescription;
    }

    // Stores the upgrade this button will apply when clicked
    public void SetUpgrade(StatsUpgrade stat)
    {
        upgrade = stat;
    }

    // Called by the button's OnClick event
    // Applies the upgrade, hides the panel, and unpauses the game
    public void OnButtonClicked()
    {
        PlayerStatManager.Instance.ApplyUpgrade(upgrade);
        GlobalHelper.Instance.ResumeGame();
        upgradePanel.SetActive(false);
    }
}
