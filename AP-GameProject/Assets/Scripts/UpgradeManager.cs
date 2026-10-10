using System;
using UnityEngine;

public enum StatUpgradeType
{
    StaminaRecovery,
    Health,
    Damage
}

/// <summary>
/// مدیریت سطح‌بندی و ارتقای ویژگی‌های بازیکنان (استامینا، هلث، دمیج) با خرج سکه.
/// </summary>
public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Currencies")]
    [SerializeField] private int totalCoins = 0;
    public int TotalCoins => totalCoins;

    [Header("Max Upgrade Levels")]
    public int maxStaminaLevel = 5;
    public int maxHealthLevel = 5;
    public int maxDamageLevel = 5;

    [Header("Stat Bonuses Per Level")]
    public float staminaRegenBonusPerLevel = 2.5f; // به ازای هر لول +2.5 واحد بازیابی در ثانیه
    public int healthBonusPerLevel = 25;           // به ازای هر لول +25 جون
    public int damageBonusPerLevel = 8;            // به ازای هر لول +8 دمیج

    [Header("Upgrade Costs")]
    public int[] staminaUpgradeCosts = new int[] { 5, 10, 18, 28, 40 };
    public int[] healthUpgradeCosts = new int[] { 5, 10, 18, 28, 40 };
    public int[] damageUpgradeCosts = new int[] { 6, 12, 20, 32, 48 };

    [Header("Knight Levels")]
    public int knightStaminaLevel = 0;
    public int knightHealthLevel = 0;
    public int knightDamageLevel = 0;

    [Header("Archer Levels")]
    public int archerStaminaLevel = 0;
    public int archerHealthLevel = 0;
    public int archerDamageLevel = 0;

    [Header("Audio")]
    public AudioClip upgradeSound;
    private AudioSource audioSource;

    public event Action OnCoinsChanged;
    public event Action OnUpgradeApplied;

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

        if (upgradeSound == null)
        {
            upgradeSound = CreateProceduralUpgradeFanfare();
        }
    }

    private void Start()
    {
        ApplyAllUpgradesToActivePlayers();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        totalCoins += amount;
        OnCoinsChanged?.Invoke();
    }

    public bool HasEnoughCoins(int cost)
    {
        return totalCoins >= cost;
    }

    public int GetUpgradeLevel(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        if (playerType == PlayerStateMachine.PlayerType.Knight)
        {
            return statType switch
            {
                StatUpgradeType.StaminaRecovery => knightStaminaLevel,
                StatUpgradeType.Health => knightHealthLevel,
                StatUpgradeType.Damage => knightDamageLevel,
                _ => 0
            };
        }
        else
        {
            return statType switch
            {
                StatUpgradeType.StaminaRecovery => archerStaminaLevel,
                StatUpgradeType.Health => archerHealthLevel,
                StatUpgradeType.Damage => archerDamageLevel,
                _ => 0
            };
        }
    }

    public int GetMaxLevel(StatUpgradeType statType)
    {
        return statType switch
        {
            StatUpgradeType.StaminaRecovery => maxStaminaLevel,
            StatUpgradeType.Health => maxHealthLevel,
            StatUpgradeType.Damage => maxDamageLevel,
            _ => 5
        };
    }

    public int GetUpgradeCost(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        int currentLevel = GetUpgradeLevel(playerType, statType);
        int maxLvl = GetMaxLevel(statType);

        if (currentLevel >= maxLvl) return -1; // حداکثر لول پر شده

        int[] costs = statType switch
        {
            StatUpgradeType.StaminaRecovery => staminaUpgradeCosts,
            StatUpgradeType.Health => healthUpgradeCosts,
            StatUpgradeType.Damage => damageUpgradeCosts,
            _ => staminaUpgradeCosts
        };

        if (currentLevel < costs.Length)
        {
            return costs[currentLevel];
        }

        // هزینه تصاعدی در صورتی که طول آرایه کمتر از مکس لول باشد
        return (currentLevel + 1) * 15;
    }

    public bool CanUpgrade(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        int cost = GetUpgradeCost(playerType, statType);
        if (cost < 0) return false; // به حداکثر لول رسیده
        return totalCoins >= cost;
    }

    public bool TryUpgrade(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        int cost = GetUpgradeCost(playerType, statType);
        if (cost < 0 || totalCoins < cost) return false;

        totalCoins -= cost;

        if (playerType == PlayerStateMachine.PlayerType.Knight)
        {
            switch (statType)
            {
                case StatUpgradeType.StaminaRecovery: knightStaminaLevel++; break;
                case StatUpgradeType.Health: knightHealthLevel++; break;
                case StatUpgradeType.Damage: knightDamageLevel++; break;
            }
        }
        else
        {
            switch (statType)
            {
                case StatUpgradeType.StaminaRecovery: archerStaminaLevel++; break;
                case StatUpgradeType.Health: archerHealthLevel++; break;
                case StatUpgradeType.Damage: archerDamageLevel++; break;
            }
        }

        PlayUpgradeSound();
        ApplyAllUpgradesToActivePlayers();

        if (UpgradeUI.Instance != null)
        {
            UpgradeUI.Instance.RefreshHUD();
            UpgradeUI.Instance.RefreshUpgradeMenu();
        }

        OnCoinsChanged?.Invoke();
        OnUpgradeApplied?.Invoke();
        return true;
    }

    public void ApplyAllUpgradesToActivePlayers()
    {
        if (PlayerStateMachine.ActivePlayers == null) return;

        foreach (var player in PlayerStateMachine.ActivePlayers)
        {
            if (player != null)
            {
                ApplyUpgradesToPlayer(player);
            }
        }
    }

    public void ApplyUpgradesToPlayer(PlayerStateMachine player)
    {
        if (player == null) return;

        bool isKnight = player.playerType == PlayerStateMachine.PlayerType.Knight;
        int stamLvl = isKnight ? knightStaminaLevel : archerStaminaLevel;
        int hpLvl = isKnight ? knightHealthLevel : archerHealthLevel;
        int dmgLvl = isKnight ? knightDamageLevel : archerDamageLevel;

        // مقادیر اولیه بیس هر هیرو
        float baseStamRegen = isKnight ? 8.5f : 14f;
        int baseHp = 100;
        int baseDmg = 25;

        float targetStamRegen = baseStamRegen + (stamLvl * staminaRegenBonusPerLevel);
        int targetHp = baseHp + (hpLvl * healthBonusPerLevel);
        int targetDmg = baseDmg + (dmgLvl * damageBonusPerLevel);

        player.SetUpgradedStats(targetHp, targetDmg, targetStamRegen);
    }

    public float GetCurrentStatValue(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        bool isKnight = playerType == PlayerStateMachine.PlayerType.Knight;
        int lvl = GetUpgradeLevel(playerType, statType);

        return statType switch
        {
            StatUpgradeType.StaminaRecovery => (isKnight ? 8.5f : 14f) + (lvl * staminaRegenBonusPerLevel),
            StatUpgradeType.Health => 100 + (lvl * healthBonusPerLevel),
            StatUpgradeType.Damage => 25 + (lvl * damageBonusPerLevel),
            _ => 0f
        };
    }

    public float GetNextStatValue(PlayerStateMachine.PlayerType playerType, StatUpgradeType statType)
    {
        bool isKnight = playerType == PlayerStateMachine.PlayerType.Knight;
        int nextLvl = GetUpgradeLevel(playerType, statType) + 1;

        return statType switch
        {
            StatUpgradeType.StaminaRecovery => (isKnight ? 8.5f : 14f) + (nextLvl * staminaRegenBonusPerLevel),
            StatUpgradeType.Health => 100 + (nextLvl * healthBonusPerLevel),
            StatUpgradeType.Damage => 25 + (nextLvl * damageBonusPerLevel),
            _ => 0f
        };
    }

    public void SaveToData(GameSaveData data)
    {
        data.totalCoins = totalCoins;
        data.knightStaminaLevel = knightStaminaLevel;
        data.knightHealthLevel = knightHealthLevel;
        data.knightDamageLevel = knightDamageLevel;

        data.archerStaminaLevel = archerStaminaLevel;
        data.archerHealthLevel = archerHealthLevel;
        data.archerDamageLevel = archerDamageLevel;
    }

    public void LoadFromData(GameSaveData data)
    {
        totalCoins = data.totalCoins;
        knightStaminaLevel = data.knightStaminaLevel;
        knightHealthLevel = data.knightHealthLevel;
        knightDamageLevel = data.knightDamageLevel;

        archerStaminaLevel = data.archerStaminaLevel;
        archerHealthLevel = data.archerHealthLevel;
        archerDamageLevel = data.archerDamageLevel;

        ApplyAllUpgradesToActivePlayers();
        OnCoinsChanged?.Invoke();
        OnUpgradeApplied?.Invoke();
    }

    private void PlayUpgradeSound()
    {
        if (audioSource != null && upgradeSound != null)
        {
            audioSource.pitch = 1.0f;
            audioSource.PlayOneShot(upgradeSound, 0.9f);
        }
    }

    /// <summary>
    /// تولید نوای پیروزی و ارتقای 4 نته (C5 - E5 - G5 - C6) با سینتی سایزر داخلی
    /// </summary>
    private AudioClip CreateProceduralUpgradeFanfare()
    {
        int sampleRate = 44100;
        float duration = 0.45f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        float[] notes = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };
        float noteDuration = duration / notes.Length;

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            int noteIndex = Mathf.Clamp((int)(t / noteDuration), 0, notes.Length - 1);
            float freq = notes[noteIndex];
            float noteT = t - (noteIndex * noteDuration);
            float env = Mathf.Clamp01(1f - (noteT / noteDuration) * 0.7f);

            samples[i] = Mathf.Sin(2 * Mathf.PI * freq * t) * 0.5f * env;
        }

        AudioClip clip = AudioClip.Create("ProceduralUpgradeFanfare", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
