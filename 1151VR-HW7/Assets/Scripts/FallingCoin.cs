using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Controls a falling collectible coin that moves downward, spins for visibility,
/// destroys itself after falling off-screen, and triggers collection events when caught by the player.
/// </summary>
public class FallingCoin : MonoBehaviour
{
    [Header("Coin Settings")]
    [SerializeField] private string coinName = "Coin";
    [SerializeField] private int value = 10;

    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float fallSpeed = 4.8f;
    [SerializeField] private float rotateSpeed = 140f;
    [SerializeField] private float destroyY = -4.2f;
    [SerializeField] private bool randomizeXOnStart = false;
    [SerializeField] private float spawnMinX = -6.8f;
    [SerializeField] private float spawnMaxX = 6.8f;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onCollected = new UnityEvent<int>();

    public event Action<FallingCoin> OnCoinCollected;

    public string CoinName => coinName;
    public int Value => value;
    public float FallSpeed => fallSpeed;

    private bool isFalling = true;
    private bool isCollected;
    private bool initializedByFactory;

    /// <summary>
    /// Configures the falling speed when spawned by <see cref="CoinFactory"/>.
    /// </summary>
    public void Initialize(float speed)
    {
        fallSpeed = Mathf.Max(0.1f, speed);
        initializedByFactory = true;
        isFalling = true;
        isCollected = false;
    }

    /// <summary>
    /// Starts or freezes vertical falling and rotation.
    /// </summary>
    public void SetFalling(bool active)
    {
        isFalling = active;
    }

    private void Start()
    {
        if (randomizeXOnStart && !initializedByFactory)
        {
            Vector3 position = transform.position;
            position.x = UnityEngine.Random.Range(spawnMinX, spawnMaxX);
            transform.position = position;
        }
    }

    private void Update()
    {
        if (!isFalling)
        {
            return;
        }

        transform.Translate(Vector3.down * (fallSpeed * Time.deltaTime), Space.World);
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !isFalling)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null || other.CompareTag("Player"))
        {
            Collect(player);
        }
    }

    private void Collect(PlayerController player)
    {
        isCollected = true;
        isFalling = false;

        OnCoinCollected?.Invoke(this);
        onCollected?.Invoke(value);

        if (player != null)
        {
            player.ReceiveCoin(this);
        }

        Destroy(gameObject);
    }
}
