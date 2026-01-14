using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu; // Панель паузы
    private bool isPaused = false;

    void Update()
    {
        // Проверяем нажатие клавиши Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f; // Останавливаем время
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f; // Возобновляем время
        isPaused = false;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Важно восстановить время перед сменой сцены
        SceneManager.LoadScene("MainMenu"); // Укажи имя сцены главного меню
    }
}
