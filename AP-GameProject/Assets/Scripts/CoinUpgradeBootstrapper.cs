using UnityEngine;

/// <summary>
/// راه‌انداز خودکار سیستم سکه و لول‌آپ.
/// تضمین می‌کند که به محض اجرای بازی در هر صحنه‌ای، سیستم بدون نیاز به تنظیمات دستی فعال شود.
/// </summary>
public static class CoinUpgradeBootstrapper
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void InitializeSystems()
    {
        // در صحنه منوی اصلی لزومی به ایجاد هاد گیم‌پلی نیست اما منیجرها می‌توانند آماده باشند
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (currentScene == "Menu") return;

        EnsureSystemObjects();
    }

    public static void EnsureSystemObjects()
    {
        if (CoinManager.Instance == null)
        {
            GameObject coinMgrObj = new GameObject("CoinManager");
            coinMgrObj.AddComponent<CoinManager>();
        }

        if (UpgradeManager.Instance == null)
        {
            GameObject upgMgrObj = new GameObject("UpgradeManager");
            upgMgrObj.AddComponent<UpgradeManager>();
        }

        if (UpgradeUI.Instance == null)
        {
            GameObject upgUIObj = new GameObject("UpgradeUI");
            upgUIObj.AddComponent<UpgradeUI>();
        }
    }
}
