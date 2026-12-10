using UnityEngine;
using System;
using System.Collections.Generic;

public class DataManager : MonoBehaviour
{
    [Serializable]
    public class ValuesWrapper
    {
        public List<int> levelCosts;
        public List<int> upgradeValues;

        public int MaxLevel()
        {
            return Math.Min(levelCosts.Count, upgradeValues.Count);
        }
    }

    public int selectedCharacterId;
    public int selectedWeaponId;
    [SerializeField] public Dictionary<UpgradablePlayerStats, ValuesWrapper> permanentUpgradeValues;
    [NonSerialized] public Dictionary<UpgradablePlayerStats, int> permanentUpgradeLevels;
    private int coins = 0;
    private static readonly string COINSFILENAME = "Coins.json";
    private static readonly string PERMANENTUPGRADESFILENAME = "PermanentUpgrades.json";
    private static DataManager instance;

    void Start()
    {
        SaveManager.Load(COINSFILENAME, out coins);

        SaveManager.Load(PERMANENTUPGRADESFILENAME, out permanentUpgradeLevels);
        if (permanentUpgradeLevels == null)
        {
            permanentUpgradeLevels = new();
            foreach(UpgradablePlayerStats stat in permanentUpgradeValues.Keys)
            {
                permanentUpgradeLevels.Add(stat, 0);
            }
        }
    }

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static DataManager getInstance() {
        return instance;
    }

    public int GetCoins()
    {
        return coins;
    }

    public void SetCoins(int newAmount)
    {
        coins = Math.Max(0, newAmount);
        
        SaveManager.Save(COINSFILENAME, coins);
    }

    public void SavePermanentUpgrades()
    {
        SaveManager.Save(PERMANENTUPGRADESFILENAME, permanentUpgradeLevels);
    }

    public int GetUpgradeBoostByName(UpgradablePlayerStats name)
    {
        ValuesWrapper upgrade = permanentUpgradeValues[name];
        int level = permanentUpgradeLevels[name];

        return level == 0 ? 0 : upgrade.upgradeValues[level - 1];
    }
}