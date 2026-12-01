using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PermanentUpgradesSceneController : MonoBehaviour
{
    private DataManager dataManager;

    void Start()
    {
        dataManager = DataManager.getInstance();

        if (!dataManager)
        {
            Debug.LogError("Nem sikerult beallitani a DataManagert.");
        } else
        {
            LoadUI();
        }
    }

    void LoadUI()
    {
        GameObject.Find("CoinCounterText").GetComponent<TextMeshProUGUI>().text = "Coins: " + dataManager.GetCoins();

        foreach (GameObject card in GameObject.FindGameObjectsWithTag("PermanentUpgradeCard")) {
            UpgradablePlayerStats name = card.GetComponentInChildren<TextMeshProUGUI>().text.MatchToUpgradableStats();
            Debug.Log("card name: " + name);

            int upgradeLevel = dataManager.permanentUpgradeLevels[name];
            
            Transform indicators = card.transform.Find("Indicators");
            for (int i = 0; i < upgradeLevel && i < indicators.childCount; i++)
            {
                indicators.transform.GetChild(i).GetChild(1).gameObject.SetActive(true);
            }

            Transform btn = card.transform.Find("Button");
            if (upgradeLevel == dataManager.permanentUpgradeValues[name].MaxLevel())
            {
                btn.GetChild(0).GetComponent<TextMeshProUGUI>().text = "MAX";
            } else
            {
                DataManager.ValuesWrapper upgrade = dataManager.permanentUpgradeValues[name];
                btn.GetChild(0).GetComponent<TextMeshProUGUI>().text = upgrade.levelCosts[upgradeLevel] + " coin";
            }

            btn.GetComponent<Button>().onClick.RemoveAllListeners();
            btn.GetComponent<Button>().onClick.AddListener(() => BuyUpgrade(name));
        }
    }

    public void BuyUpgrade(UpgradablePlayerStats name)
    {
        int upgradeLevel = dataManager.permanentUpgradeLevels[name];
        int maxLevel = dataManager.permanentUpgradeValues[name].MaxLevel();

        if (upgradeLevel >= maxLevel)
        {
            return;
        }

        int upgradeCost = dataManager.permanentUpgradeValues[name].levelCosts[upgradeLevel];
        if (dataManager.permanentUpgradeLevels[name] < maxLevel && dataManager.GetCoins() >= upgradeCost)
        {
            dataManager.permanentUpgradeLevels[name] += 1;

            dataManager.SavePermanentUpgrades();
            dataManager.SetCoins(dataManager.GetCoins() - upgradeCost);
            LoadUI();
        }
    }
}
