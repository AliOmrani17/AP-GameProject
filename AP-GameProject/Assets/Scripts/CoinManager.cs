using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// مدیریت کل سیستم سکه‌ها: تولید سکه در هنگام مرگ دشمنان، مدیریت صدای دینگ سکه،
/// و ارسال ایونت جمع‌آوری سکه به هاد و سیستم ارتقا.
/// </summary>
public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [Header("Prefab & Spawning")]
    [Tooltip("پریفب سکه (اختیاری؛ در صورت خالی بودن به صورت خودکار ساخته می‌شود)")]
    public GameObject coinPrefab;

    [Header("Audio Settings")]
    public AudioClip coinPickupSound;
    [Range(0f, 1f)] public float soundVolume = 0.85f;
    private AudioSource audioSource;

    [Header("HUD Feedback")]
    public Action<int> OnCoinCollectedEvent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        if (coinPickupSound == null)
        {
            coinPickupSound = CreateProceduralCoinChime();
        }
    }

    /// <summary>
    /// تولید سکه در موقعیت مشخص در بازی (مثلاً هنگام مرگ انمی)
    /// </summary>
    public void SpawnCoins(Vector3 spawnPosition, int count, int valuePerCoin = 1)
    {
        if (count <= 0) return;

        for (int i = 0; i < count; i++)
        {
            GameObject coinObj;
            if (coinPrefab != null)
            {
                coinObj = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                coinObj = CreateCoinInstance(spawnPosition);
            }

            CoinCollectible collectible = coinObj.GetComponent<CoinCollectible>();
            if (collectible != null)
            {
                collectible.coinValue = valuePerCoin;
            }
        }
    }

    private GameObject CreateCoinInstance(Vector3 spawnPosition)
    {
        GameObject obj = new GameObject("ShadowAsh_Drop");
        obj.transform.position = spawnPosition;
        obj.transform.localScale = new Vector3(0.55f, 0.55f, 1f);

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        obj.AddComponent<CoinCollectible>();
        return obj;
    }

    /// <summary>
    /// وقتی سکه به بازیکن برخورد می‌کند یا جذب می‌شود
    /// </summary>
    public void CollectCoin(PlayerStateMachine player, int value, Vector3 worldPosition)
    {
        // پخش صدای دینگ سکه
        PlayCoinSound();

        // اضافه کردن سکه به موجودی ارتقا
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.AddCoins(value);
        }

        // فیدبک به رابط کاربری
        OnCoinCollectedEvent?.Invoke(value);
    }

    public void PlayCoinSound()
    {
        if (audioSource != null && coinPickupSound != null)
        {
            // تغییر جزئی پیچ صدا برای لذت‌بخش‌تر شدن جمع‌آوری متوالی سکه‌ها
            audioSource.pitch = UnityEngine.Random.Range(0.95f, 1.15f);
            audioSource.PlayOneShot(coinPickupSound, soundVolume);
        }
    }

    /// <summary>
    /// تولید صدای زنگوله/دینگ شفاف و کریستالی با ترکیب هارمونیک دو فرکانس در کد، بدون نیاز به فایل خارجی
    /// </summary>
    private AudioClip CreateProceduralCoinChime()
    {
        int sampleRate = 44100;
        float duration = 0.22f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        float freq1 = 987.77f;  // نت B5
        float freq2 = 1318.51f; // نت E6 (هارمونی چهارم درست)

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Exp(-t * 16f); // افت نمایی سریع
            float wave1 = Mathf.Sin(2 * Mathf.PI * freq1 * t);
            float wave2 = Mathf.Sin(2 * Mathf.PI * freq2 * t);
            samples[i] = (wave1 * 0.6f + wave2 * 0.4f) * envelope;
        }

        AudioClip clip = AudioClip.Create("ProceduralCoinChime", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
