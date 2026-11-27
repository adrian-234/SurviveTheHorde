using UnityEngine;
public class LevelupCardController : GenericCardController
{
    //Kulso adatok
    private static LevelUpOptions options;

    //Egyebek
    private GenericPlayer.UpgradableStats currentUpgrade;
    private int currentUpgradeValue;

    protected override void InstantiateStaticFields()
    {
        base.InstantiateStaticFields();
        if (!options)
            options = GameObject.Find("LevelUpOptions").GetComponent<LevelUpOptions>();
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

        int upgradeId = Random.Range(0, options.options.Count);
        int rarity = Random.Range(0, 100);
        rarity += player.GetLuck();

        currentUpgrade = options.options[upgradeId].stat;

        //Fejlesztesi opcio nevenek es tipusanak kiirasa
        texts[0].text = options.options[upgradeId].name;
        if (rarity >= options.legendaryChance)
        {
            currentUpgradeValue = options.options[upgradeId].legendaryValue;
            titleBg.color = options.legendaryColor;
            divider.color = options.legendaryColor;
        } else if (rarity >= options.rareChance)
        {
            currentUpgradeValue = options.options[upgradeId].rareValue;
            titleBg.color = options.rareColor;
            divider.color = options.rareColor;
        } else if (rarity >= options.uncommonChance)
        {
            currentUpgradeValue = options.options[upgradeId].uncommonValue;
            titleBg.color = options.uncommonColor;
            divider.color = options.uncommonColor;
        } else
        {
            currentUpgradeValue = options.options[upgradeId].commonValue;
            titleBg.color = options.commonColor;
            divider.color = options.commonColor;
        }
        texts[1].text = $"<b>+{currentUpgradeValue}%</b> {options.options[upgradeId].name}";

        //Fejlesztesi opciohoz tartozo kep megjelenitese
        image.sprite = options.options[upgradeId].imgSrc;

        Canvas.ForceUpdateCanvases();
        texts[0].ForceMeshUpdate();

        animator.SetTrigger("Flip");

        currentCoroutine = StartCoroutine(AnimateTitle());
    }

    protected override void ApplySelected()
    {
        player.AddBoostByName(currentUpgrade, currentUpgradeValue);

        UIManager.LevelUpScreenEnd();
    }
}
