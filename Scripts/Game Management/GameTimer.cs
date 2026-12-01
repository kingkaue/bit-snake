using TMPro;
using UnityEngine;

// Singleton that tracks elapsed game time and displays it
public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    private float elapsedTime;
    public float ElapsedTime => elapsedTime;
    [SerializeField] private TextMeshProUGUI timerText;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Increments elapsed time each frame and refreshes the displayed string
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        timerText.text = GetFormattedTime();
    }

    // Converts elapsed seconds into a formatted string
    public string GetFormattedTime()
    {
        int minutes = (int)(elapsedTime / 60);
        int seconds = (int)(elapsedTime % 60);
        return string.Format("{0:00} : {1:00}", minutes, seconds);
    }
}
