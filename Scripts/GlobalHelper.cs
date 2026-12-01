using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalHelper : MonoBehaviour
{
    public static GlobalHelper Instance { get; private set; }
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (losePanel && losePanel.activeSelf)
            losePanel.SetActive(false);
    }
    
    public void PauseGame()
    {
        Time.timeScale = 0;
    }
    
    public void ResumeGame()
    {
        Time.timeScale = 1;
    }
    
    public void Lose()
    {
        PauseGame();
        losePanel.SetActive(true);
        finalScoreText.text = ScoreManager.Instance.GetScore().ToString();  // Displays final score in lose panel
    }
    
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
    
    public void Retry()
    {
        ResumeGame();   // Sets time scale to 1 so game doesn't start paused
        SceneManager.LoadScene("Game");
    }
}