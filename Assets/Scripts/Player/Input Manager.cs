using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput.OnFootActions onFoot;
    public PlayerInput.OnFootActions OnFoot => onFoot;
    private PlayerShoot shooter;
    private PlayerMotor motor;
    private PlayerLook look;

    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;

        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        shooter = GetComponent<PlayerShoot>();

        onFoot.Jump.performed += ctx => { if (IsPlaying()) motor.Jump(); };

        onFoot.Slide.performed += ctx =>
        {
            if (IsPlaying())
            {
                Debug.Log("Slide Input Pressed");
                motor.Slide();
            }
        };

        onFoot.Shoot.performed += ctx => { if (IsPlaying()) shooter.Shoot(); };
        onFoot.Escape.performed += ctx => { if (IsPlaying()) GameManager.Instance.TogglePause(); };
    }

    void FixedUpdate()
    {
        if (!IsPlaying()) return;
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    void LateUpdate()
    {
        if (!IsPlaying()) return;
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    void OnEnable() => onFoot.Enable();
    void OnDisable() => onFoot.Disable();

    private bool IsPlaying()
    {
        return GameManager.Instance != null && GameManager.Instance.State == GameState.Playing;
    }
}
