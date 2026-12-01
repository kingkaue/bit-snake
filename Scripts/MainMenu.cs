using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject howToPlayPanel;

    public void Awake()
    {
        howToPlayPanel.SetActive(false);
    }
    
    public void Play()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Game");
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void ToggleHowToPlay()
    {
        howToPlayPanel.SetActive(!howToPlayPanel.activeSelf);
    }
}