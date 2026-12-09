using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 1.5f;
    public float runSpeed = 3f;
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;
    public Animator animator; 
    
    public Transform cameraTransform;
    public CanvasGroup vignetteGroup;

    private CharacterController _controller;
    private Vector3 _velocity;
    private bool _isCrouching = false;
    private float _originalHeight;
    private Vector3 _originalCenter;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _originalHeight = _controller.height;
        _originalCenter = _controller.center;
    }

         void Update()
    {
        // Гравитация
        if (_controller.isGrounded && _velocity.y < 0)
            _velocity.y = -2f;

        // Ввод (WASD)
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Направление камеры
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 moveDirection = (camForward * z + camRight * x).normalized;

        // Скорость
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) && !_isCrouching ? runSpeed : walkSpeed;
        if (_isCrouching) currentSpeed = walkSpeed / 2f;

        // Движение
        if (moveDirection.magnitude >= 0.1f)
        {
            _controller.Move(moveDirection * currentSpeed * Time.deltaTime);
            
            // Заставляем персонажа всегда смотреть туда же, куда смотрит камера (для стрейфа)
            Vector3 lookDirection = camForward;
            lookDirection.y = 0;
            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), 10f * Time.deltaTime);
            }
        }

        // Прыжок
        if (Input.GetButtonDown("Jump") && _controller.isGrounded && !_isCrouching)
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // Присед
        if (Input.GetKeyDown(KeyCode.C))
        {
            _isCrouching = !_isCrouching;
            _controller.height = _isCrouching ? _originalHeight / 2f : _originalHeight;
            _controller.center = _isCrouching ? new Vector3(_originalCenter.x, _originalCenter.y / 2f, _originalCenter.z) : _originalCenter;
            if (vignetteGroup != null) vignetteGroup.alpha = _isCrouching ? 1f : 0f; 
        }

        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);

         // === АНИМАЦИЯ ===
        if (animator != null)
        {
            // Определяем множитель: если бежим, умножаем сигнал на 3, чтобы попасть в зону Run_Forward
            float speedMultiplier = Input.GetKey(KeyCode.LeftShift) && !_isCrouching ? 3f : 1f;

            // Передаем в Animator значения WASD, умноженные на множитель
            animator.SetFloat("InputX", x * speedMultiplier, 0.1f, Time.deltaTime);
            animator.SetFloat("InputZ", z * speedMultiplier, 0.1f, Time.deltaTime);
            
            // Возвращаем стандартную скорость анимации (убираем ускорение через animator.speed, 
            // так как теперь у нас есть настоящая анимация бега)
            animator.speed = 1f;
        }
    }
}