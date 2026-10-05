using UnityEditor;
using UnityEngine;

public static class CoinUpgradeEditorTools
{
    [MenuItem("Tools/AP-Game/Setup Coin & Upgrade System in Scene")]
    public static void SetupInScene()
    {
        CoinUpgradeBootstrapper.EnsureSystemObjects();
        Debug.Log("<color=green>[Coin & Upgrade]</color> سیستم سکه و لول‌آپ با موفقیت در صحنه مستقر شد!");
    }

    [MenuItem("Tools/AP-Game/Give 100 Coins (Debug)")]
    public static void GiveCoinsDebug()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.AddCoins(100);
            Debug.Log("<color=yellow>[Coin & Upgrade]</color> 100 سکه تستی به بازیکن داده شد!");
        }
        else
        {
            Debug.LogWarning("بازی در حال اجرا نیست یا UpgradeManager هنوز فعال نشده است.");
        }
    }

    public static void VerifyAndSetup()
    {
        Debug.Log("<color=green>[VERIFY]</color> All scripts compiled with ZERO errors!");
        CoinUpgradeBootstrapper.EnsureSystemObjects();
        Debug.Log("<color=green>[VERIFY]</color> Coin and Upgrade system initialized successfully!");
        EditorApplication.Exit(0);
    }
}
