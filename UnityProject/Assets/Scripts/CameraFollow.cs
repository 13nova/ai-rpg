using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings (Fable Style)")]
    public float distance = 4f;       // Дистанция от игрока
    public float height = 1.8f;       // Высота камеры (чуть выше плеча)
    public float shoulderOffset = 0.5f; // Смещение вправо
    public float mouseSensitivity = 600f;
    
    [Header("Limits")]
    public float minPitch = -30f;
    public float maxPitch = 70f;

    private float _yaw = 0f;
    private float _pitch = 0f;
    private Vector3 _currentRotation;

    void Start()
    {
        // Прячем курсор при старте игры
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Получаем ввод мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        _yaw += mouseX;
        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

        // 2. Вычисляем идеальную позицию камеры
        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0);
        
        // Смещение: вправо (X), вверх (Y), назад (Z)
        Vector3 offset = new Vector3(shoulderOffset, height, -distance);
        Vector3 desiredPosition = target.position + rotation * offset;

        // 3. Проверка на столкновение со стенами (чтобы камера не уходила в текстуры)
        Vector3 directionToTarget = desiredPosition - target.position;
        RaycastHit hit;
        if (Physics.SphereCast(target.position + Vector3.up * height, 0.2f, directionToTarget.normalized, out hit, distance))
        {
            // Если стена ближе, ставим камеру перед стеной
            desiredPosition = target.position + directionToTarget.normalized * (hit.distance - 0.1f);
        }

        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f); // Смотрим на уровень груди/головы
    }
}