using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroController : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;
    public FirstPersonController playerController;
    public Camera cam;
    public CameraShake shake;

    [Header("UI")]
    public Image fadeImage;
    public Text subtitleText;
    public Text objectiveText;
    public Text continueText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip runSound;
    public AudioClip fallImpactSound;
    public AudioClip whisperSound;

    [Header("Movement")]
    public float runSpeed = 6f;

    bool waitForSpace = false;

    void Start()
    {
        playerController.enabled = false;
        subtitleText.text = "";
        objectiveText.text = "";
        continueText.text = "";

        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        // === 0–2 сек: бег ===
        shake.intensity = 0.15f;
        audioSource.PlayOneShot(runSound);
        yield return RunForward(2f);

        // === 2–3.5 сек: черный экран ===
        yield return FadeToBlack(0.3f);
        yield return new WaitForSeconds(1.2f);
        yield return FadeFromBlack(0.3f);

        // === 3.5–6 сек: бег + оборачивание ===
        yield return RunAndLookBack(2.5f);

        // === 6–7.5 сек: черный экран ===
        yield return FadeToBlack(0.3f);
        yield return new WaitForSeconds(1.2f);

        // === 7.5–10.5 сек: спотыкание и падение ===
        yield return FadeFromBlack(0.2f);
        yield return StumbleAndFall(3f);

        // === финал: чёрный экран + диалог 911 ===
        yield return FadeToBlack(0.4f);

        // Включаем субтитры
        subtitleText.gameObject.SetActive(true);
        audioSource.PlayOneShot(whisperSound);
        // Реплика 1: оператор
        subtitleText.text = "Это 911, что у вас произошло?";
        yield return new WaitForSeconds(3f);

        // Реплика 2: игрок (в панике)
        subtitleText.text = "ПОЖАЛУЙСТА, ПОМОГИТЕ МНЕ, Я В ЛЕСУ!";
        yield return new WaitForSeconds(2.5f);

        // Реплика 3: оператор (спокойно)
        subtitleText.text = "Не паникуйте. Ближайший полицейский юнит в 5 минутах от вас.\nПопытайтесь выбраться из леса за это время!";
        yield return new WaitForSeconds(5f);

        // Исчезновение текста
        subtitleText.text = "";
        yield return FadeFromBlack(1f);

        objectiveText.text = "Найдите 4 обрывка карты, чтобы выбраться из леса";
        continueText.text = "Нажмите ПРОБЕЛ, чтобы продолжить";
        waitForSpace = true;
    }

    void Update()
    {
        if (waitForSpace && Input.GetKeyDown(KeyCode.Space))
        {
            objectiveText.text = "";
            continueText.text = "";
            shake.intensity = 0f;
            playerController.enabled = true;
            enabled = false;
        }
    }

    // =========================
    //      АНИМАЦИИ
    // =========================

    IEnumerator RunForward(float time)
    {
        float t = 0;
        while (t < time)
        {
            controller.Move(transform.forward * runSpeed * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator RunAndLookBack(float time)
    {
        float t = 0;
        float lookAmount = 0f;

        while (t < time)
        {
            controller.Move(transform.forward * runSpeed * Time.deltaTime);

            lookAmount = Mathf.Lerp(0f, 50f, t / time);
            cam.transform.localRotation = Quaternion.Euler(0, lookAmount, 0);

            t += Time.deltaTime;
            yield return null;
        }

        cam.transform.localRotation = Quaternion.identity;
    }

    IEnumerator StumbleAndFall(float totalTime)
    {
        // Проигрываем звук удара в момент падения (примерно на 1.2 сек)
        float impactTime = 1.2f;

        // Начинаем с лёгкой тряски
        shake.intensity = 0.2f;

        float t = 0f;
        Vector3 originalCamRotation = cam.transform.localEulerAngles;

        while (t < totalTime)
        {
            // ——— Этап 1: бег (0–0.8 сек) ———
            if (t < 0.8f)
            {
                controller.Move(transform.forward * runSpeed * Time.deltaTime);
            }
            // ——— Этап 2: спотыкание → остановка (0.8–1.2 сек) ———
            else if (t < 1.2f)
            {
                // Замедляемся
                float slowdown = 1f - ((t - 0.8f) / 0.4f);
                controller.Move(transform.forward * runSpeed * slowdown * Time.deltaTime);
            }
            // ——— Этап 3: падение (после 1.2 сек) ———
            else
            {
                // Больше не двигаемся
                // Можно даже чуть "отскочить назад", но не обязательно
            }

            // ——— Наклон камеры: плавно вниз до ~30 градусов ———
            float tilt;
            if (t < impactTime)
            {
                // Плавный наклон вперёд
                tilt = Mathf.Lerp(0f, 30f, t / impactTime);
            }
            else
            {
                // Резкий "удар" — фиксируем наклон или слегка подпрыгиваем
                tilt = 30f + Mathf.Sin((t - impactTime) * 20f) * 2f; // лёгкая дрожь после удара
            }

            cam.transform.localRotation = Quaternion.Euler(tilt, 0, 0);

            // Проигрываем звук удара один раз
            if (t < impactTime && t + Time.deltaTime >= impactTime)
            {
                if (fallImpactSound != null)
                    audioSource.PlayOneShot(fallImpactSound);

                // Усиливаем тряску на мгновение
                shake.intensity = 0.4f;
                Invoke(nameof(ResetShake), 0.3f); // через 0.3 сек убрать тряску
            }

            t += Time.deltaTime;
            yield return null;
        }

        // Финальное положение камеры — лёгкий наклон (или вернуть к норме, если нужно)
        cam.transform.localRotation = Quaternion.Euler(15f, 0, 0);
    }

    void ResetShake()
    {
        shake.intensity = 0f;
    }

    // =========================
    //      FADE
    // =========================

    IEnumerator FadeToBlack(float time)
    {
        yield return Fade(0f, 1f, time);
    }

    IEnumerator FadeFromBlack(float time)
    {
        yield return Fade(1f, 0f, time);
    }

    IEnumerator Fade(float from, float to, float time)
    {
        float t = 0;
        Color c = fadeImage.color;


        while (t < time)
        {
            c.a = Mathf.Lerp(from, to, t / time);
            fadeImage.color = c;
            t += Time.deltaTime;
            yield return null;
        }

        c.a = to;
        fadeImage.color = c;
    }
}

