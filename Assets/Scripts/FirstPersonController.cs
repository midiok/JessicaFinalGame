using UnityEngine;

/// <summary>
/// FirstPersonController — плавное движение от первого лица:
/// - ходьба (WASD)
/// - бег (удерживать Left Shift)
/// - прыжок (Space)
/// - плавное ускорение/торможение
/// - мышь для поворота камеры (чувствительность и сглаживание)
/// Требования: GameObject с CharacterController + дочерняя камера.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Скорость при ходьбе (м/с)")]
    public float walkSpeed = 4f;
    [Tooltip("Скорость при беге (м/с)")]
    public float runSpeed = 8f;
    [Tooltip("Время (сек) для сглаживания смены скорости")]
    public float speedSmoothTime = 0.12f;
    [Tooltip("Мультипликатор контроля в воздухе (0 = нет управления)")]
    [Range(0f, 1f)]
    public float airControlPercent = 0.6f;

    [Header("Jump & Gravity")]
    [Tooltip("Высота прыжка в метрах")]
    public float jumpHeight = 1.6f;
    [Tooltip("Сила гравитации (положительное значение)")]
    public float gravity = 9.81f;
    [Tooltip("Минимальная высота поверхности, считаться ли мы на земле (для сглаживания)")]
    public float groundedOffset = -0.14f;
    [Tooltip("Радиус/длина проверки на землю (используется CharacterController.isGrounded в основном)")]
    public float groundedRadius = 0.3f;

    [Header("Mouse Look")]
    [Tooltip("Чувствительность мыши")]
    public Vector2 lookSensitivity = new Vector2(1.5f, 1.5f);
    [Tooltip("Максимальный угол взгляда вверх/вниз (в градусах)")]
    public float maxLookAngle = 89f;
    [Tooltip("Сглаживать вращение камеры (Time.delta)")]
    public float mouseSmoothTime = 0.03f;

    [Header("References")]
    [Tooltip("Дочерняя камера персонажа")]
    public Camera playerCamera;

    [Header("Footsteps")]
    [Tooltip("Звуки шагов)")]
    public AudioClip[] footstepSounds;

    [Tooltip("Интервал между шагами в секундах (например, 0.4 при ходьбе)")]
    public float footstepInterval = 0.4f;

    [Tooltip("Громкость шагов")]
    [Range(0f, 1f)]
    public float footstepVolume = 0.6f;

    private AudioSource audioSource;
    private float lastFootstepTime = 0f;

    // приватные поля
    CharacterController controller;
    float velocityY; // вертикальная скорость персонажа
    float currentSpeed;
    float speedVelocity; // вспомогательная переменная для SmoothDamp
    Vector2 currentLookVelocity;
    float yaw; // поворот по Y (вокруг вертикали)
    float pitch; // наклон камеры (вперед/назад)

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
        {
            // если не назначена камера — ищем в дочерних объектах
            playerCamera = GetComponentInChildren<Camera>();
            if (playerCamera == null)
                Debug.LogWarning("FirstPersonController: не найдена камера. Назначьте playerCamera.");
        }

        // Заблокировать курсор для FPS
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Инициализация углов из текущего вращения
        yaw = transform.eulerAngles.y;
        if (playerCamera) pitch = playerCamera.transform.localEulerAngles.x;

        // Найдём или создадим AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }
    }

    void Update()
    {
        // Сначала обрабатываем поворот камеры
        UpdateMouseLook();

        // Затем обработка движения и прыжков
        UpdateMovement();
    }

    /// <summary>
    /// Обработка поворота мышью (плавное)
    /// </summary>
    void UpdateMouseLook()
    {
        // Получаем движение мыши (старый Input)
        float mouseX = Input.GetAxisRaw("Mouse X") * lookSensitivity.x;
        float mouseY = Input.GetAxisRaw("Mouse Y") * lookSensitivity.y;

        // Плавное сглаживание движения мыши
        Vector2 targetLookDelta = new Vector2(mouseX, mouseY);
        currentLookVelocity = Vector2.Lerp(currentLookVelocity, targetLookDelta, 1f - Mathf.Exp(-mouseSmoothTime * 60f));

        yaw += currentLookVelocity.x;
        pitch -= currentLookVelocity.y;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        // Применяем повороты
        transform.rotation = Quaternion.Euler(0f, yaw, 0f); // поворот корпуса по Y
        if (playerCamera)
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); // наклон камеры
    }

    /// <summary>
    /// Обработка перемещения, бега и прыжка
    /// </summary>
    void UpdateMovement()
    {
        // Получаем ввод WASD/стрелки
        float inputX = Input.GetAxisRaw("Horizontal"); // A, D
        float inputZ = Input.GetAxisRaw("Vertical");   // W, S

        Vector3 inputDir = new Vector3(inputX, 0f, inputZ);
        inputDir = Vector3.ClampMagnitude(inputDir, 1f);

        // Преобразуем локальный ввод в мировой (ориентация персонажа)
        Vector3 worldInput = transform.TransformDirection(inputDir);

        // Определяем цель скорости: бег или ходьба
        bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float targetSpeed = (isRunning ? runSpeed : walkSpeed) * worldInput.magnitude;

        // Если в воздухе — уменьшим контроль над скоростью
        float smoothTime = speedSmoothTime;
        if (!controller.isGrounded)
        {
            // При полёте увеличиваем сглаживание (меньше отклика)
            smoothTime = Mathf.Max(0.01f, speedSmoothTime / Mathf.Lerp(1f, 0.1f, airControlPercent));
        }

        // Плавно меняем текущую скорость к целевой
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, smoothTime);
        // === Воспроизведение звуков шагов ===
        if (controller.isGrounded && currentSpeed > 0.1f && footstepSounds.Length > 0)
        {
            float actualInterval = footstepInterval * (walkSpeed / currentSpeed); // быстрее шаги при беге
            actualInterval = Mathf.Clamp(actualInterval, 0.15f, footstepInterval); // ограничим минимум

            if (Time.time - lastFootstepTime >= actualInterval)
            {
                AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
                audioSource.PlayOneShot(clip, footstepVolume);
                lastFootstepTime = Time.time;
            }
        }

        // Вычисляем горизонтальную составляющую движения
        Vector3 horizontalVelocity = worldInput.normalized * currentSpeed;

        // Обработка гравитации и прыжка
        // Если стоим на земле и вертикальная скорость отрицательна — подправим её для стабильности
        if (controller.isGrounded)
        {
            // Небольшое смещение вниз для точности контакта с землёй
            velocityY = Mathf.Max(velocityY, -2f);

            // Прыжок
            if (Input.GetButtonDown("Jump"))
            {
                // формула для высоты прыжка: v = sqrt(2 * g * h)
                velocityY = Mathf.Sqrt(2f * gravity * jumpHeight);
            }
        }
        else
        {
            // Находим силу притяжения (усиливаем гравитацию для более плотного "падающего" чувства)
            velocityY -= gravity * Time.deltaTime;
        }

        // Собираем итоговую скорость
        Vector3 velocity = horizontalVelocity + Vector3.up * velocityY;

        // Передвижение через CharacterController (обрабатывает столкновения и скольжение по склонам)
        controller.Move(velocity * Time.deltaTime);
    }

    // Опционально: визуализация в редакторе для отладки
    void OnDrawGizmosSelected()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        Gizmos.color = Color.yellow;
        // показываем направление взгляда
        Gizmos.DrawLine(transform.position + Vector3.up * 1.6f, transform.position + transform.forward * 2f + Vector3.up * 1.6f);
    }
}
