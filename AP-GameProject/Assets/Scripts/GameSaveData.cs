using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SavedItem
{
    public string itemName;
    public int amount;
}

[System.Serializable]
public class GameSaveData
{
    public Vector3 knightPosition;
    public int knightHealth;
    public bool knightWeaponUnlocked;
    public List<SavedItem> knightItems = new List<SavedItem>();

    public Vector3 archerPosition;
    public int archerHealth;
    public bool archerWeaponUnlocked;
    public List<SavedItem> archerItems = new List<SavedItem>();

    public List<string> destroyedItems = new List<string>();

    public bool isMap2Active;

    public Vector3 bossPosition;
    public int bossHealth;
    public int bossPhase;
    public bool bossEnraged;
    public bool isBossDead;
}