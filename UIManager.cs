using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Менеджер пользовательского интерфейса и настроек оптимизации (7 семестр)
public class UIManager : MonoBehaviour
{
    [Header("Панели интерфейса")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject inventoryPanel;

    [Header("Индикаторы и настройки")]
    [SerializeField] private Image timePhaseIcon;
    [SerializeField] private Sprite daySprite;
    [SerializeField] private Sprite nightSprite;
    [SerializeField] private Slider volumeSlider;

    private bool isPaused = false;

    private void Awake()
    {
        // Фиксация стабильного FPS для мобильных устройств
        Application.targetFrameRate = 60;
    }

    private void OnEnable() => TimeShiftManager.OnTimeChanged += UpdateTimeIcon;
    private void OnDisable() => TimeShiftManager.OnTimeChanged -= UpdateTimeIcon;

    private void UpdateTimeIcon(bool isDay)
    {
        if (timePhaseIcon != null)
        {
            timePhaseIcon.sprite = isDay ? daySprite : nightSprite;
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ToggleInventory()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    public void ShowWinScreen()
    {
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
