using UnityEngine;

/// <summary>
/// Spawns Gold (1000), Silver (100), and Copper (10) coin prefabs at random horizontal positions
/// with Inspector-tunable Interval, Speed, and Rate parameters.
/// </summary>
public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    [SerializeField] private GameObject goldCoinPrefab;
    [SerializeField] private GameObject silverCoinPrefab;
    [SerializeField] private GameObject copperCoinPrefab;

    [Header("Interval (Seconds)")]
    [SerializeField, Min(0.05f)] private float spawnInterval = 0.9f;
    [SerializeField, Min(0f)] private float initialSpawnDelay = 0.25f;

    [Header("Speed (Units / Second)")]
    [SerializeField, Min(0.1f)] private float fallSpeed = 4.8f;
    [SerializeField, Min(0f)] private float speedVariance = 0.8f;
    [SerializeField, Min(0.1f)] private float goldSpeedMultiplier = 1.35f;
    [SerializeField, Min(0.1f)] private float silverSpeedMultiplier = 1.15f;
    [SerializeField, Min(0.1f)] private float copperSpeedMultiplier = 1.0f;

    [Header("Rate (Relative Spawn Weights)")]
    [SerializeField, Min(0f)] private float goldSpawnRate = 15f;
    [SerializeField, Min(0f)] private float silverSpawnRate = 35f;
    [SerializeField, Min(0f)] private float copperSpawnRate = 50f;

    [Header("Spawn Position Range")]
    [SerializeField] private float spawnMinX = -6.8f;
    [SerializeField] private float spawnMaxX = 6.8f;
    [SerializeField] private float spawnY = 10.2f;
    [SerializeField] private float spawnZ = 0f;

    [Header("Lifecycle")]
    [SerializeField] private bool spawnOnStart = true;

    public float SpawnInterval
    {
        get => spawnInterval;
        set => spawnInterval = Mathf.Max(0.05f, value);
    }

    public float FallSpeed
    {
        get => fallSpeed;
        set => fallSpeed = Mathf.Max(0.1f, value);
    }

    public float GoldSpawnRate
    {
        get => goldSpawnRate;
        set => goldSpawnRate = Mathf.Max(0f, value);
    }

    public float SilverSpawnRate
    {
        get => silverSpawnRate;
        set => silverSpawnRate = Mathf.Max(0f, value);
    }

    public float CopperSpawnRate
    {
        get => copperSpawnRate;
        set => copperSpawnRate = Mathf.Max(0f, value);
    }

    private bool isSpawning;
    private float spawnTimer;

    private void Start()
    {
        if (spawnOnStart)
        {
            StartSpawning();
        }
    }

    private void Update()
    {
        if (!isSpawning)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnCoin();
            spawnTimer = Mathf.Max(0.05f, spawnInterval);
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        spawnTimer = initialSpawnDelay;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    /// <summary>
    /// Instantiates one weighted-random coin at a random X coordinate within the spawn range.
    /// </summary>
    public GameObject SpawnCoin()
    {
        if (!TrySelectCoin(out GameObject prefab, out float speedMultiplier))
        {
            Debug.LogWarning("[CoinFactory] No valid coin prefab or positive spawn rate is configured.");
            return null;
        }

        float minX = Mathf.Min(spawnMinX, spawnMaxX);
        float maxX = Mathf.Max(spawnMinX, spawnMaxX);
        Vector3 spawnPosition = new Vector3(Random.Range(minX, maxX), spawnY, spawnZ);

        GameObject instance = Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        FallingCoin coin = instance.GetComponent<FallingCoin>();
        if (coin != null)
        {
            float baseSpeed = fallSpeed + Random.Range(-speedVariance, speedVariance);
            coin.Initialize(Mathf.Max(0.5f, baseSpeed * speedMultiplier));
        }

        return instance;
    }

    public void FreezeSpawnedCoins()
    {
        FallingCoin[] coins = GetComponentsInChildren<FallingCoin>();
        for (int i = 0; i < coins.Length; i++)
        {
            coins[i].SetFalling(false);
        }
    }

    public void ClearSpawnedCoins()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private bool TrySelectCoin(out GameObject prefab, out float speedMultiplier)
    {
        float goldWeight = goldCoinPrefab != null ? Mathf.Max(0f, goldSpawnRate) : 0f;
        float silverWeight = silverCoinPrefab != null ? Mathf.Max(0f, silverSpawnRate) : 0f;
        float copperWeight = copperCoinPrefab != null ? Mathf.Max(0f, copperSpawnRate) : 0f;
        float totalWeight = goldWeight + silverWeight + copperWeight;

        if (totalWeight <= 0f)
        {
            prefab = null;
            speedMultiplier = 1f;
            return false;
        }

        float roll = Random.Range(0f, totalWeight);
        if (roll < goldWeight)
        {
            prefab = goldCoinPrefab;
            speedMultiplier = goldSpeedMultiplier;
            return true;
        }

        if (roll < goldWeight + silverWeight)
        {
            prefab = silverCoinPrefab;
            speedMultiplier = silverSpeedMultiplier;
            return true;
        }

        prefab = copperCoinPrefab;
        speedMultiplier = copperSpeedMultiplier;
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = new Vector3(spawnMinX, spawnY, spawnZ);
        Vector3 right = new Vector3(spawnMaxX, spawnY, spawnZ);
        Gizmos.DrawLine(left, right);
        Gizmos.DrawSphere(left, 0.2f);
        Gizmos.DrawSphere(right, 0.2f);
    }
}
