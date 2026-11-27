using UnityEngine;
using System.Collections.Generic;
using System;

public class DropboxCardController : GenericCardController
{
    //Kulso adatok
    private static DropboxOptions options;

    //Egyebek
    // private static Dictionary<DropboxOption.Rarity, List<DropboxOption>> optionsByRarity = new();
    private List<StatUpgradeValue> currentUpgradeValues;

    protected override void InstantiateStaticFields()
    {
        base.InstantiateStaticFields();
        if (!options)
        {
            options = GameObject.Find("DropboxOptions").GetComponent<DropboxOptions>();

            // foreach(DropboxOption.Rarity rarity in Enum.GetValues(typeof(DropboxOption.Rarity)))
            // {
            //     optionsByRarity.Add(rarity, new List<DropboxOption>());
            // }
            // foreach (DropboxOption option in options.options)
            // {
            //     optionsByRarity[option.rarity].Add(option);
            // }
        }
    }

    private DropboxOption.Rarity GetRandomRarity()
    {
        DropboxOption.Rarity rarityClass;
        do
        {
            int rarity = UnityEngine.Random.Range(0, 100);
            rarity += player.GetLuck();

            if (rarity >= options.legendaryChance)
            {
                rarityClass = DropboxOption.Rarity.Legendary;
            } else if (rarity >= options.rareChance)
            {
                rarityClass = DropboxOption.Rarity.Rare;
            } else if (rarity >= options.uncommonChance)
            {
                rarityClass = DropboxOption.Rarity.Uncommon;
            } else 
            {
                rarityClass = DropboxOption.Rarity.Commmon;
            }
        } while(options.options[rarityClass].Count == 0);

        return rarityClass;
    }

    public override void RefreshCard()
    {
        if (!didStart)
        {
            missedStart = true;
            return;
        }

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }

        DropboxOption.Rarity rarityClass = GetRandomRarity();
        switch(rarityClass)
        {
            case DropboxOption.Rarity.Legendary:
                titleBg.color = options.legendaryColor;
                divider.color = options.legendaryColor;
                break;
            case DropboxOption.Rarity.Rare:
                titleBg.color = options.rareColor;
                divider.color = options.rareColor;
                break;
            case DropboxOption.Rarity.Uncommon:
                titleBg.color = options.uncommonColor;
                divider.color = options.uncommonColor;
                break;
            case DropboxOption.Rarity.Commmon:
                titleBg.color = options.commonColor;
                divider.color = options.commonColor;
                break;
        }

        int upgradeId = UnityEngine.Random.Range(0, options.options[rarityClass].Count);

        //Fejlesztesi opcio nevenek es tipusanak kiirasa
        currentUpgradeValues = options.options[rarityClass][upgradeId].statUpgradeValues;
        texts[0].text = options.options[rarityClass][upgradeId].name;
        texts[1].text = options.options[rarityClass][upgradeId].description;

        //Fejlesztesi opciohoz tartozo kep megjelenitese
        image.sprite = options.options[rarityClass][upgradeId].imgSrc;

        Canvas.ForceUpdateCanvases();
        texts[0].ForceMeshUpdate();

        animator.SetTrigger("Flip");

        currentCoroutine = StartCoroutine(AnimateTitle());
    }

    protected override void ApplySelected()
    {
        if (currentUpgradeValues == null)
            return;

        foreach(StatUpgradeValue upgrade in currentUpgradeValues)
        {
            player.AddBoostByName(upgrade.stat, upgrade.value);
        }

        UIManager.DropboxScreenEnd();
    }
}
