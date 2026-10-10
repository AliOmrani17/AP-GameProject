using UnityEngine;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public bool loadOnStart = true;

    [Header("UI Panel")]
    public CanvasGroup saveNotificationPanel;
    public float fadeDuration = 0.5f;
    public float displayDuration = 1.5f;

    [Header("Inventory References")]
    public CollectibleManager knightInventory;
    public CollectibleManager archerInventory;
    public List<ItemData> allItemsDatabase;

    [Header("Map State")]
    public bool isMap2Active;
    public GameObject[] map1Objects;
    public GameObject[] map2Objects;

    [Header("Boss Reference")]
    public BossStateMachine boss;

    [Header("Enemies Reference")]
    public EnemyBase[] enemiesToSave;

    public List<string> runtimeDestroyedItems = new List<string>();

    private string saveFilePath;

    private void Awake()
    {
        Instance = this;
        saveFilePath = Application.persistentDataPath + "/gamesave.json";

        if (saveNotificationPanel != null)
        {
            saveNotificationPanel.alpha = 0f;
            saveNotificationPanel.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (loadOnStart)
        {
            StartCoroutine(DelayedLoadRoutine());
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            DeleteSaveAndReset();
        }

        // کلید دیباگ تستی برای باز شدن در و گرفتن سلاح و لباس هر دو بازیکن
        if (Input.GetKeyDown(KeyCode.Slash) || Input.GetKeyDown(KeyCode.KeypadDivide))
        {
            UnlockAllAndOpenDoorDebug();
        }
    }

    public void UnlockAllAndOpenDoorDebug()
    {
        Debug.Log("<color=green>[DEBUG CHEAT]</color> کلید / فشرده شد: در باز شد و اسلحه و لباس هر دو بازیکن آنلاک شد.");

        // 1. باز کردن در مرحله ۱
        DoorLevel1[] doors = Object.FindObjectsByType<DoorLevel1>();
        foreach (var door in doors)
        {
            door.SetOpenedDirectly();
        }

        // 2. آنلاک کردن لباس و سلاح برای شوالیه و آرچر
        PlayerStateMachine[] players = Object.FindObjectsByType<PlayerStateMachine>();
        foreach (var player in players)
        {
            player.UnlockWeaponAndSkin();
        }

        // 3. نمایش فیدبک بصری روی صفحه
        if (saveNotificationPanel != null)
        {
            if (notificationCoroutine != null) StopCoroutine(notificationCoroutine);
            notificationCoroutine = StartCoroutine(ShowNotificationRoutine());
        }
    }

    private IEnumerator DelayedLoadRoutine()
    {
        yield return new WaitForSeconds(0.05f);
        LoadGame();
    }

    private Coroutine notificationCoroutine;

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        PlayerStateMachine[] players = Object.FindObjectsByType<PlayerStateMachine>();
        foreach (var player in players)
        {
            SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

            if (player.playerType == PlayerStateMachine.PlayerType.Knight)
            {
                data.knightPosition = player.transform.position;
                data.knightHealth = player.currentHealth;
                data.knightWeaponUnlocked = player.isWeaponUnlocked;
                data.knightLayer = player.gameObject.layer;
                data.knightFloor = player.currentFloor;
                if (sr != null) data.knightSortingLayer = sr.sortingLayerName;
            }
            else if (player.playerType == PlayerStateMachine.PlayerType.Archer)
            {
                data.archerPosition = player.transform.position;
                data.archerHealth = player.currentHealth;
                data.archerWeaponUnlocked = player.isWeaponUnlocked;
                data.archerLayer = player.gameObject.layer;
                data.archerFloor = player.currentFloor;
                if (sr != null) data.archerSortingLayer = sr.sortingLayerName;
            }
        }

        if (knightInventory != null && knightInventory.collectedItems != null)
        {
            foreach (var slot in knightInventory.collectedItems)
            {
                if (slot != null && slot.item != null)
                {
                    data.knightItems.Add(new SavedItem { itemName = slot.item.itemName, amount = slot.amount });
                }
            }
        }

        if (archerInventory != null && archerInventory.collectedItems != null)
        {
            foreach (var slot in archerInventory.collectedItems)
            {
                if (slot != null && slot.item != null)
                {
                    data.archerItems.Add(new SavedItem { itemName = slot.item.itemName, amount = slot.amount });
                }
            }
        }

        data.destroyedItems = new List<string>(runtimeDestroyedItems);
        data.isMap2Active = this.isMap2Active;

        DoorLevel1 door = Object.FindAnyObjectByType<DoorLevel1>();
        if (door != null)
        {
            data.isDoorOpened = door.isOpened;
        }

        if (boss != null)
        {
            data.bossPosition = boss.transform.position;
            data.bossHealth = boss.currentHealth;
            data.bossEnraged = boss.isEnraged;
            data.isBossDead = boss.currentHealth <= 0;
        }

        if (enemiesToSave != null)
        {
            for (int i = 0; i < enemiesToSave.Length; i++)
            {
                SavedEnemy eData = new SavedEnemy();
                eData.enemyID = "EnemyIndex_" + i;

                if (enemiesToSave[i] == null)
                {
                    eData.isDead = true;
                    eData.health = 0;
                    eData.position = Vector3.zero;
                }
                else
                {
                    eData.position = enemiesToSave[i].transform.position;
                    eData.health = enemiesToSave[i].currentHealth;
                    eData.isDead = enemiesToSave[i].isDead;
                }

                data.savedEnemies.Add(eData);
            }
        }

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.SaveToData(data);
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);

        if (saveNotificationPanel != null)
        {
            if (notificationCoroutine != null) StopCoroutine(notificationCoroutine);
            notificationCoroutine = StartCoroutine(ShowNotificationRoutine());
        }
    }

    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

            PlayerStateMachine[] players = Object.FindObjectsByType<PlayerStateMachine>();
            foreach (var player in players)
            {
                SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

                if (player.playerType == PlayerStateMachine.PlayerType.Knight)
                {
                    player.transform.position = data.knightPosition;
                    player.isDead = false;
                    player.currentHealth = player.maxHealth;
                    Collider2D col = player.GetComponent<Collider2D>();
                    if (col != null) col.enabled = true;
                    if (!PlayerStateMachine.ActivePlayers.Contains(player)) PlayerStateMachine.ActivePlayers.Add(player);

                    if (data.knightWeaponUnlocked) player.UnlockWeaponAndSkin();

                    player.gameObject.layer = data.knightLayer;
                    if (data.knightFloor > 0) player.currentFloor = data.knightFloor;
                    if (sr != null && !string.IsNullOrEmpty(data.knightSortingLayer))
                    {
                        sr.sortingLayerName = data.knightSortingLayer;
                    }
                }
                else if (player.playerType == PlayerStateMachine.PlayerType.Archer)
                {
                    player.transform.position = data.archerPosition;
                    player.isDead = false;
                    player.currentHealth = player.maxHealth;
                    Collider2D col = player.GetComponent<Collider2D>();
                    if (col != null) col.enabled = true;
                    if (!PlayerStateMachine.ActivePlayers.Contains(player)) PlayerStateMachine.ActivePlayers.Add(player);

                    if (data.archerWeaponUnlocked) player.UnlockWeaponAndSkin();

                    player.gameObject.layer = data.archerLayer;
                    if (data.archerFloor > 0) player.currentFloor = data.archerFloor;
                    if (sr != null && !string.IsNullOrEmpty(data.archerSortingLayer))
                    {
                        sr.sortingLayerName = data.archerSortingLayer;
                    }
                }
            }

            RestoreInventory(knightInventory, data.knightItems);
            RestoreInventory(archerInventory, data.archerItems);

            if (data.destroyedItems != null)
            {
                runtimeDestroyedItems = data.destroyedItems;
                Collectible[] allCollectiblesInScene = Object.FindObjectsByType<Collectible>();
                foreach (var col in allCollectiblesInScene)
                {
                    if (runtimeDestroyedItems.Contains(col.GetItemID()))
                    {
                        Destroy(col.gameObject);
                    }
                }
            }

            this.isMap2Active = data.isMap2Active;
            if (this.isMap2Active)
            {
                if (map1Objects != null)
                {
                    foreach (var obj in map1Objects)
                    {
                        if (obj != null) obj.SetActive(false);
                    }
                }
                if (map2Objects != null)
                {
                    foreach (var obj in map2Objects)
                    {
                        if (obj != null) obj.SetActive(true);
                    }
                }
            }

            DoorLevel1 door = Object.FindAnyObjectByType<DoorLevel1>();
            if (door != null && data.isDoorOpened)
            {
                door.SetOpenedDirectly();
            }

            if (boss != null)
            {
                if (data.isBossDead)
                {
                    boss.gameObject.SetActive(false);
                    BossFightStarter starter = Object.FindAnyObjectByType<BossFightStarter>();
                    if (starter != null)
                    {
                        starter.gameObject.SetActive(false);
                    }
                }
                else if (data.bossHealth > 0 && data.bossHealth < boss.maxHealth)
                {
                    boss.transform.position = data.bossPosition;
                    boss.currentHealth = data.bossHealth;
                    boss.isEnraged = data.bossEnraged;
                }
            }

            if (enemiesToSave != null)
            {
                for (int i = 0; i < enemiesToSave.Length; i++)
                {
                    if (enemiesToSave[i] == null) continue;

                    SavedEnemy savedEnemyData = data.savedEnemies.Find(e => e.enemyID == "EnemyIndex_" + i);

                    if (savedEnemyData != null)
                    {
                        if (savedEnemyData.isDead)
                        {
                            enemiesToSave[i].gameObject.SetActive(false);
                        }
                        else
                        {
                            enemiesToSave[i].transform.position = savedEnemyData.position;
                            enemiesToSave[i].currentHealth = savedEnemyData.health;
                            enemiesToSave[i].isDead = false;
                        }
                    }
                }
            }

            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.LoadFromData(data);
            }
        }
    }

    private void RestoreInventory(CollectibleManager inventory, List<SavedItem> savedItems)
    {
        if (inventory == null || savedItems == null) return;

        inventory.collectedItems.Clear();

        foreach (var savedItem in savedItems)
        {
            ItemData foundItem = allItemsDatabase.Find(x => x.itemName == savedItem.itemName);

            if (foundItem != null)
            {
                for (int i = 0; i < savedItem.amount; i++)
                {
                    inventory.AddItem(foundItem);
                }
            }
        }

        if (inventory.ui != null) inventory.ui.Refresh();
    }

    public void DeleteSaveAndReset()
    {
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator ShowNotificationRoutine()
    {
        saveNotificationPanel.gameObject.SetActive(true);
        saveNotificationPanel.alpha = 0f;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            saveNotificationPanel.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            yield return null;
        }
        saveNotificationPanel.alpha = 1f;

        yield return new WaitForSeconds(displayDuration);

        t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            saveNotificationPanel.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            yield return null;
        }
        saveNotificationPanel.alpha = 0f;
        saveNotificationPanel.gameObject.SetActive(false);
    }
}