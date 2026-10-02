using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PvPManager : MonoBehaviour
{
    public static PvPManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject pvpAnnouncementPanel;
    public TextMeshProUGUI pvpTitleText;
    public TextMeshProUGUI pvpSubText;

    [Header("Endgame Cutscene Events")]
    public List<CutsceneEvent> preDuelEvents = new List<CutsceneEvent>();
    public List<CutsceneEvent> knightWinsEvents = new List<CutsceneEvent>();
    public List<CutsceneEvent> archerWinsEvents = new List<CutsceneEvent>();
    public List<CutsceneEvent> peaceTruceEvents = new List<CutsceneEvent>();

    [Header("PvP Settings")]
    public float duelStartDelay = 2.0f;
    public float truceWaitTime = 12f;

    private bool pvpInitiated = false;
    private bool duelEnded = false;
    private float peacefulTimer = 0f;
    private int initialKnightHealth;
    private int initialArcherHealth;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (pvpAnnouncementPanel != null)
        {
            pvpAnnouncementPanel.SetActive(false);
        }
        PlayerStateMachine.IsPvPActive = false;
    }

    private void Update()
    {
        if (PlayerStateMachine.IsPvPActive && !duelEnded)
        {
            // Check for secret peace/truce ending: if neither attacks or takes damage
            PlayerStateMachine knight = GetPlayer(PlayerStateMachine.PlayerType.Knight);
            PlayerStateMachine archer = GetPlayer(PlayerStateMachine.PlayerType.Archer);

            if (knight != null && archer != null && !knight.isDead && !archer.isDead)
            {
                if (knight.currentHealth == initialKnightHealth && archer.currentHealth == initialArcherHealth)
                {
                    peacefulTimer += Time.deltaTime;
                    if (peacefulTimer >= truceWaitTime && peaceTruceEvents.Count > 0)
                    {
                        duelEnded = true;
                        PlayerStateMachine.IsPvPActive = false;
                        StartCoroutine(PlayPeacefulEndingRoutine());
                    }
                }
                else
                {
                    // Damage taken, reset peace timer
                    peacefulTimer = 0f;
                }
            }
        }
    }

    public void TriggerPvPSequence()
    {
        if (pvpInitiated) return;
        pvpInitiated = true;

        StartCoroutine(StartPvPRoutine());
    }

    private IEnumerator StartPvPRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        // 1. Play Confrontation Cutscene
        if (preDuelEvents != null && preDuelEvents.Count > 0 && CutsceneManager.Instance != null)
        {
            CutsceneManager.Instance.StartCutscene(preDuelEvents);

            while (CutsceneManager.Instance.isPlaying)
            {
                yield return null;
            }
        }

        yield return new WaitForSeconds(0.5f);

        // 2. Announce the Final Duel UI
        if (pvpAnnouncementPanel != null)
        {
            pvpAnnouncementPanel.SetActive(true);
            if (pvpTitleText != null) pvpTitleText.text = "THE FINAL DUEL";
            if (pvpSubText != null) pvpSubText.text = "Only One Survives...";
        }

        // 3. Reset and Balance Player Health
        PlayerStateMachine knight = GetPlayer(PlayerStateMachine.PlayerType.Knight);
        PlayerStateMachine archer = GetPlayer(PlayerStateMachine.PlayerType.Archer);

        if (knight != null)
        {
            knight.currentHealth = knight.maxHealth;
            initialKnightHealth = knight.maxHealth;
        }

        if (archer != null)
        {
            archer.currentHealth = archer.maxHealth;
            initialArcherHealth = archer.maxHealth;
        }

        yield return new WaitForSeconds(duelStartDelay);

        if (pvpAnnouncementPanel != null)
        {
            pvpAnnouncementPanel.SetActive(false);
        }

        // 4. Activate PvP mode
        PlayerStateMachine.IsPvPActive = true;
    }

    public void OnPlayerDefeated(PlayerStateMachine defeatedPlayer)
    {
        if (duelEnded) return;
        duelEnded = true;
        PlayerStateMachine.IsPvPActive = false;

        StartCoroutine(DuelOverRoutine(defeatedPlayer));
    }

    private IEnumerator DuelOverRoutine(PlayerStateMachine defeatedPlayer)
    {
        yield return new WaitForSeconds(1.5f);

        if (defeatedPlayer.playerType == PlayerStateMachine.PlayerType.Knight)
        {
            // Archer Won!
            if (archerWinsEvents != null && archerWinsEvents.Count > 0 && CutsceneManager.Instance != null)
            {
                CutsceneManager.Instance.StartCutscene(archerWinsEvents);
                while (CutsceneManager.Instance.isPlaying) yield return null;
            }
        }
        else
        {
            // Knight Won!
            if (knightWinsEvents != null && knightWinsEvents.Count > 0 && CutsceneManager.Instance != null)
            {
                CutsceneManager.Instance.StartCutscene(knightWinsEvents);
                while (CutsceneManager.Instance.isPlaying) yield return null;
            }
        }

        yield return new WaitForSeconds(1f);

        // Show Game Over / Win Menu
        GameOverManager gameOverManager = Object.FindAnyObjectByType<GameOverManager>();
        if (gameOverManager != null)
        {
            gameOverManager.ShowWinMenu();
        }
    }

    private IEnumerator PlayPeacefulEndingRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        if (CutsceneManager.Instance != null && peaceTruceEvents.Count > 0)
        {
            CutsceneManager.Instance.StartCutscene(peaceTruceEvents);
            while (CutsceneManager.Instance.isPlaying) yield return null;
        }

        yield return new WaitForSeconds(1f);

        GameOverManager gameOverManager = Object.FindAnyObjectByType<GameOverManager>();
        if (gameOverManager != null)
        {
            gameOverManager.ShowWinMenu();
        }
    }

    private PlayerStateMachine GetPlayer(PlayerStateMachine.PlayerType type)
    {
        foreach (var p in PlayerStateMachine.ActivePlayers)
        {
            if (p != null && p.playerType == type) return p;
        }
        return null;
    }
}
