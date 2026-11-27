using UnityEngine;
using System;
using System.Collections.Generic;
 
[Serializable]
public struct StatUpgradeValue
{
    public GenericPlayer.UpgradableStats stat;
    public int value;
}

[Serializable]
public struct DropboxOption
{

    public enum Rarity
    {
        Commmon,
        Uncommon,
        Rare,
        Legendary
    }

    public string name, description;
    public Sprite imgSrc;
    public List<StatUpgradeValue> statUpgradeValues;
}

public class DropboxOptions : MonoBehaviour
{
    public Color commonColor;
    public Color uncommonColor;
    public Color rareColor;
    public Color legendaryColor;

    public int uncommonChance;
    public int rareChance;
    public int legendaryChance;

    [SerializeField] public Dictionary<DropboxOption.Rarity, List<DropboxOption>> options;
}
