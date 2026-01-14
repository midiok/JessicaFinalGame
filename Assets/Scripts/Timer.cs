using UnityEngine;
using UnityEngine.UI;

public class DelayedStartTimer : MonoBehaviour
{
    [Header("Настройки")]
    public float delayBeforeSpace = 5f;     // Сколько секунд ждать, прежде чем разрешить пробел
    public float countdownTime = 300f;       // 5 минут = 300 секунд

    [Header("UI")]
    public Text timerText;                   // Отображение времени (ММ:СС)
    public Text countdownHintText;           // Подсказка: "Нажмите ПРОБЕЛ для старта" (опционально)
    public GameObject loseText;              // Надпись "Время вышло!"

    [Header("Аудио")]
    public AudioSource loseSound;

    private float currentTime;
    private bool canPressSpace = false;
    private bool isCountdownRunning = false;
    private bool isGameOver = false;

    void Start()
    {
        // Инициализация
        currentTime = countdownTime;
        isCountdownRunning = false;
        isGameOver = false;

        // Скрыть надписи
        if (loseText != null) loseText.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
        if (countdownHintText != null) countdownHintText.text = "Ожидание...";

        // Запуск отсчёта ожидания
        StartCoroutine(EnableSpaceAfterDelay());
    }

    System.Collections.IEnumerator EnableSpaceAfterDelay()
    {
        float elapsed = 0f;
        while (elapsed < delayBeforeSpace)
        {
            if (countdownHintText != null)
            {
                int secLeft = Mathf.CeilToInt(delayBeforeSpace - elapsed);
                countdownHintText.text = $"Полиция в пути... {secLeft:D2}";
            }
            Debug.Log(elapsed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        canPressSpace = true;
        if (countdownHintText != null)
            countdownHintText.text = "Нажмите ПРОБЕЛ, чтобы начать побег!";
    }

    void Update()
    {
        if (isGameOver) return;

        // Запуск таймера по пробелу (только после разблокировки)
        if (canPressSpace && !isCountdownRunning && Input.GetKeyDown(KeyCode.Space))
        {
            StartCountdown();
        }

        // Обновление таймера
        if (isCountdownRunning)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0f)
            {
                currentTime = 0f;
                GameOver();
            }
            UpdateTimerDisplay();
        }
    }

    void StartCountdown()
    {
        isCountdownRunning = true;
        canPressSpace = false; // больше нельзя жать пробел

        // Показать таймер
        if (timerText != null)
        {
            timerText.gameObject.SetActive(true);
            UpdateTimerDisplay();
        }

        // Скрыть подсказку
        if (countdownHintText != null)
            countdownHintText.gameObject.SetActive(false);
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        timerText.text = $"{minutes}:{seconds:D2}";
    }

    void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (timerText != null)
            timerText.gameObject.SetActive(false);

        if (loseText != null)
            loseText.SetActive(true);

        if (loseSound != null)
            loseSound.Play();

        Time.timeScale = 0f; // остановить игру
    }
}