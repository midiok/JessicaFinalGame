using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Sound Toggle")]
    public UnityEngine.UI.Button soundToggleButton;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private bool isSoundEnabled = true;

    void Start()
    {
        // Восстанавливаем настройки звука (если сохраняли)
        LoadSoundSettings();

        // Обновляем UI
        UpdateSoundToggleUI();

        // Подписываемся на нажатие кнопки
        if (soundToggleButton != null)
            soundToggleButton.onClick.AddListener(ToggleSound);
    }

    public void OnStartGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void OnExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ToggleSound()
    {
        isSoundEnabled = !isSoundEnabled;
        AudioListener.volume = isSoundEnabled ? 1f : 0f;
        UpdateSoundToggleUI();

        // Опционально: сохраните выбор (PlayerPrefs)
        PlayerPrefs.SetInt("SoundEnabled", isSoundEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    void UpdateSoundToggleUI()
    {
        if (soundToggleButton == null || soundToggleButton.image == null) return;

        if (isSoundEnabled)
        {
            soundToggleButton.image.sprite = soundOnSprite;
        }
        else
        {
            soundToggleButton.image.sprite = soundOffSprite;
        }
    }

    void LoadSoundSettings()
    {
        if (PlayerPrefs.HasKey("SoundEnabled"))
        {
            isSoundEnabled = PlayerPrefs.GetInt("SoundEnabled") == 1;
        }
        else
        {
            isSoundEnabled = true; // по умолчанию вкл
        }
        AudioListener.volume = isSoundEnabled ? 1f : 0f;
    }
}