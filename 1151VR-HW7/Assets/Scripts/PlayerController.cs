using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Moves the 3D player character left and right across the catching lane
/// and notifies <see cref="GameDirector"/> whenever a coin is caught.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0.5f)] private float moveSpeed = 10f;
    [SerializeField, Min(0.5f)] private float moveLimitX = 6.8f;
    [SerializeField] private float tiltAngle = 10f;
    [SerializeField] private float tiltSmoothSpeed = 12f;

    [Header("References")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private GameDirector gameDirector;

    public event Action<FallingCoin> OnCoinCaught;

    private bool canMove = true;
    private Vector3 initialPosition;

    private void Awake()
    {
        initialPosition = transform.position;

        if (gameDirector == null)
        {
            gameDirector = FindAnyObjectByType<GameDirector>();
        }
    }

    private void Update()
    {
        float horizontal = canMove ? ReadHorizontalInput() : 0f;

        if (canMove && Mathf.Abs(horizontal) > 0.001f)
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x + horizontal * moveSpeed * Time.deltaTime, -moveLimitX, moveLimitX);
            transform.position = position;
        }

        if (visualRoot != null)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, -horizontal * tiltAngle);
            visualRoot.localRotation = Quaternion.Slerp(
                visualRoot.localRotation,
                targetRotation,
                tiltSmoothSpeed * Time.deltaTime
            );
        }
    }

    /// <summary>
    /// Called when the character catches a <see cref="FallingCoin"/>.
    /// </summary>
    public void ReceiveCoin(FallingCoin coin)
    {
        if (coin == null || !canMove)
        {
            return;
        }

        OnCoinCaught?.Invoke(coin);

        if (gameDirector == null)
        {
            gameDirector = FindAnyObjectByType<GameDirector>();
        }

        if (gameDirector != null)
        {
            gameDirector.AddMoney(coin.Value);
        }
    }

    public void SetCanMove(bool enabled)
    {
        canMove = enabled;
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
        if (visualRoot != null)
        {
            visualRoot.localRotation = Quaternion.identity;
        }
    }

    private static float ReadHorizontalInput()
    {
#if ENABLE_INPUT_SYSTEM
        float value = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                value -= 1f;
            }
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                value += 1f;
            }
        }

        if (Mathf.Approximately(value, 0f) && Gamepad.current != null)
        {
            float stickX = Gamepad.current.leftStick.x.ReadValue();
            if (Mathf.Abs(stickX) > 0.1f)
            {
                value = stickX;
            }
        }

        return Mathf.Clamp(value, -1f, 1f);
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }
}
