using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnlockCharacter : MonoBehaviour
{
    [Serializable]
    public struct CharacterUnlockInfo {
        public string name;
        public int unlockCost;
        public Sprite characterThumbnail;
        public GameObject cardImage;
        public GameObject panel;
    }


    public List<CharacterUnlockInfo> characterUnlockInfos;

    [SerializeField] private string SaveLocation;
    private DataManager dataManager;
    private Dictionary<string, bool> characterUnlocks;

    void Start()
    {
        dataManager = DataManager.getInstance();
        
        LoadAndRefreshUI();
    }

    void LoadAndRefreshUI()
    {
        SaveManager.Load(SaveLocation, out characterUnlocks);
        if (characterUnlocks == null)
        {
            characterUnlocks = new();
            foreach (var characterUnlockInfo in characterUnlockInfos)
            {
                characterUnlocks.Add(characterUnlockInfo.name, false);
            }
        }

        GameObject.Find("CoinCounterText").GetComponent<TextMeshProUGUI>().text = "Coins: " + dataManager.GetCoins();

        foreach(CharacterUnlockInfo info in characterUnlockInfos)
        {
            if (characterUnlocks[info.name])
            {
                Image cardImage = info.cardImage.GetComponent<Image>();
                cardImage.sprite = info.characterThumbnail;
                cardImage.color = new Color(255, 255, 255);

                Image panelImage = info.panel.transform.Find("Viewport/Content/Image - Bg/Image").GetComponent<Image>();
                panelImage.sprite = info.characterThumbnail;
                panelImage.color = new Color(255, 255, 255);

                info.panel.transform.Find("Viewport/Content/UnlockBtn - Shadow").gameObject.SetActive(false);
                info.panel.transform.Find("Viewport/Content/StartBtn - Shadow").gameObject.SetActive(true);
            }
        }
    }

    public void UnlockCharacterByName(string characterName)
    {
        foreach(CharacterUnlockInfo info in characterUnlockInfos)
        {
            if (info.name.ToLower() == characterName.ToLower() && info.unlockCost <= dataManager.GetCoins())
            {
                dataManager.SetCoins(dataManager.GetCoins() - info.unlockCost);
                characterUnlocks[info.name] = true;
                SaveManager.Save(SaveLocation, characterUnlocks);
                LoadAndRefreshUI();
            }
        }       
    }
}
