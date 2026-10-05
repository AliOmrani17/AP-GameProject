using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SavedItem
{
    public string itemName;
    public int amount;
}

[System.Serializable]
public class SavedEnemy
{
    public string enemyID;
    public Vector3 position;
    public int health;
    public bool isDead;
}

[System.Serializable]
public class GameSaveData
{
    public Vector3 knightPosition;
    public int knightHealth;
    public bool knightWeaponUnlocked;
    public int knightLayer;
    public string knightSortingLayer;
    public int knightFloor = 1;
    public List<SavedItem> knightItems = new List<SavedItem>();

    public Vector3 archerPosition;
    public int archerHealth;
    public bool archerWeaponUnlocked;
    public int archerLayer;
    public string archerSortingLayer;
    public int archerFloor = 1;
    public List<SavedItem> archerItems = new List<SavedItem>();

    public List<string> destroyedItems = new List<string>();

    public bool isMap2Active;
    public bool isDoorOpened;

    public Vector3 bossPosition;
    public int bossHealth;
    public int bossPhase;
    public bool bossEnraged;
    public bool isBossDead;

    public List<SavedEnemy> savedEnemies = new List<SavedEnemy>();
    
    // اطلاعات سکه‌ها و سیستم ارتقا
    public int totalCoins;
    public int knightHealthLevel;
    public int knightDamageLevel;
    public int knightStaminaLevel;
    public int archerHealthLevel;
    public int archerDamageLevel;
    public int archerStaminaLevel;
}