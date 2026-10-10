using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// راه‌انداز خودکار سیستم سکه، ارتقا و هاد (Coin, Upgrade and HUD Bootstrapper).
/// در هر زمان از اجرای بازی و با بارگذاری هر صحنه (شروع بازی، منو، ریستارت پس از مرگ)،
/// ایجاد و پایداری CoinManager، UpgradeManager و UpgradeUI را تضمین می‌کند.
/// </summary>
public static class CoinUpgradeBootstrapper
{
    private static bool isSubscribed = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void InitializeSystems()
    {
        if (!isSubscribed)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            isSubscribed = true;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void CheckInitialScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene != "Menu")
        {
            EnsureSystemObjects();
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu") return;
        EnsureSystemObjects();
    }

    public static void EnsureSystemObjects()
    {
        if (UpgradeManager.Instance == null)
        {
            GameObject upgMgrObj = new GameObject("UpgradeManager");
            upgMgrObj.AddComponent<UpgradeManager>();
            Object.DontDestroyOnLoad(upgMgrObj);
        }

        if (CoinManager.Instance == null)
        {
            GameObject coinMgrObj = new GameObject("CoinManager");
            coinMgrObj.AddComponent<CoinManager>();
            Object.DontDestroyOnLoad(coinMgrObj);
        }

        if (UpgradeUI.Instance == null)
        {
            GameObject upgUIObj = new GameObject("UpgradeUI");
            upgUIObj.AddComponent<UpgradeUI>();
            Object.DontDestroyOnLoad(upgUIObj);
        }
        else
        {
            UpgradeUI.Instance.RebindToCurrentScene();
        }
    }
}
