//using UnityEngine;
//using UnityEngine.SceneManagement;
//using TMPro;
//using System.Collections;

//public class FinalSceneController : MonoBehaviour
//{
//    [Header("References")]
//    public Camera mainCamera;
//    public GameObject player; // если нужно отключить управление

//    [Header("UI")]
//    public Canvas finalCanvas;
//    public TMP_Text endingText;

//    [Header("Audio")]
//    public AudioSource audioSource;
//    public AudioClip tauntVoice;   // "Ты думала так легко сбежать?"
//    public AudioClip screamerSound; // резкий скример-звук

//    [Header("Timing")]
//    public float delayBeforeVoice = 2f;
//    public float delayAfterVoice = 0.5f;

//    void Start()
//    {
//        // Скрыть текст сначала
//        endingText.gameObject.SetActive(false);
//        finalCanvas.gameObject.SetActive(true);

//        // Отключить управление игроком (если используется FirstPersonController)
//        if (player != null)
//        {
//            var playerController = player.GetComponent<PlayerController>(); // ← замени на имя твоего скрипта
//            if (playerController != null) playerController.enabled = false;
//        }

//        // Убедись, что камера не трясётся
//        var shake = mainCamera.GetComponent<CameraShake>();
//        if (shake != null) shake.intensity = 0f;

//        // Запуск последовательности
//        StartCoroutine(FinalSequence());
//    }

//    IEnumerator FinalSequence()
//    {
//        yield return new WaitForSeconds(delayBeforeVoice);
//        screamerImage.gameObject.SetActive(true);
//        StartCoroutine(HideScreamerAfter(0.15f)); // мелькнёт на 150 мс
//        // Проигрываем голос
//        if (tauntVoice != null)
//        {
//            audioSource.PlayOneShot(tauntVoice);
//        }

//        yield return new WaitForSeconds(delayAfterVoice);

//        // СКРИМЕР: мгновенная вспышка (опционально — см. шаг 3)
//        if (screamerSound != null)
//        {
//            audioSource.PlayOneShot(screamerSound);
//        }

//        // Мгновенно затемнить экран
//        endingText.text = ""; // сначала чистим
//        endingText.gameObject.SetActive(true);
//        endingText.color = new Color(0, 0, 0, 0); // прозрачный чёрный

//        // Быстро затемнить
//        float fadeTime = 0.3f;
//        float t = 0;
//        while (t < fadeTime)
//        {
//            t += Time.deltaTime;
//            float alpha = Mathf.Lerp(0, 1, t / fadeTime);
//            endingText.color = new Color(0, 0, 0, alpha);
//            yield return null;
//        }
//        endingText.color = Color.black;

//        // Показать надпись через мгновение
//        yield return new WaitForSeconds(0.5f);
//        endingText.text = "Продолжение следует...";

//        // Можно оставить навсегда или выйти через 5 сек
//        yield return new WaitForSeconds(10f);

//        SceneManager.LoadScene("MainMenu");
//    }
//    IEnumerator HideScreamerAfter(float delay)
//    {
//        yield return new WaitForSeconds(delay);
//        screamerImage.gameObject.SetActive(false);
//    }
//}