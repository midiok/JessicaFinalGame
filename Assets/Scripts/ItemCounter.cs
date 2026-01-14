using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // ← обязательно добавь это

public class ItemCounter : MonoBehaviour
{
    public static ItemCounter Instance;

    public Text counterText;
    public int requiredItems = 4;

    private int itemCount = 0;

    void Awake()
    {
        // Паттерн Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // опционально, если переход между сценами

        UpdateText();
    }

    public void AddItem()
    {
        itemCount++;
        UpdateText();

        if (itemCount >= requiredItems)
        {
            Debug.Log("Все 4 предмета собраны! БЕГИТЕ!");
            SceneManager.LoadScene("FinalScene");
        }
    }

    void UpdateText()
    {
        counterText.text = "Найдено: " + itemCount + " / " + requiredItems;
    }
}