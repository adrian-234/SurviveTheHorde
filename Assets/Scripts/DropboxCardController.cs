using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using System;

public class DropboxCardController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float TitleMoveSpeed, TitleAnimationStartDelay, TitleEndWaitTime;

    //Kulso adatok
    private static GenericPlayer player;
    private static UIManager UIManager;
    private static DropboxOptions options;

    //Sajat UI elemek
    private Animator animator;
    private TextMeshProUGUI[] texts;
    private RectTransform titleRectTransform, titleMaskRectTransform;
    private Image image, titleBg, divider;

    //Egyebek
    private static Dictionary<DropboxOption.Rarity, List<DropboxOption>> optionsByRarity = new();
    private List<StatUpgradeValue> currentUpgradeValues;
    private bool missedStart = false;
    private WaitForSecondsRealtime _TitleEndWaitTime, _TitleAnimationStartDelay;
    private Coroutine currentCoroutine;

    void Start()
    {
        if (!player)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<GenericPlayer>();
            UIManager = FindFirstObjectByType<UIManager>();
            options = GameObject.Find("DropboxOptions").GetComponent<DropboxOptions>();

            //TODO Unity 6.6-al az options.options alapvetően tudna lenni dictionary
            foreach(DropboxOption.Rarity rarity in Enum.GetValues(typeof(DropboxOption.Rarity)))
            {
                optionsByRarity.Add(rarity, new List<DropboxOption>());
            }
            foreach (DropboxOption option in options.options)
            {
                optionsByRarity[option.rarity].Add(option);
            }
        }

        texts = GetComponentsInChildren<TextMeshProUGUI>();
        titleRectTransform = texts[0].gameObject.GetComponent<RectTransform>();
        titleMaskRectTransform = transform.Find("Title/Mask").GetComponent<RectTransform>();
        
        Image[] images = gameObject.GetComponentsInChildren<Image>();
        titleBg = images[1];
        image = images[8];
        divider = images[9];

        animator = gameObject.GetComponent<Animator>();

        _TitleAnimationStartDelay = new(TitleAnimationStartDelay);
        _TitleEndWaitTime = new(TitleEndWaitTime);

        gameObject.GetComponent<Button>().onClick.AddListener(ApplySelected);

        if (missedStart)
        {
            RefreshCard();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        animator.SetTrigger("Hover");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        animator.ResetTrigger("Hover");
        animator.SetTrigger("Normal");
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
        } while(optionsByRarity[rarityClass].Count == 0);

        return rarityClass;
    }

    public void RefreshCard()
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

        int upgradeId = UnityEngine.Random.Range(0, optionsByRarity[rarityClass].Count);

        //Fejlesztesi opcio nevenek es tipusanak kiirasa
        // currentUpgrade = optionsByRarity[rarityClass][upgradeId].name;
        currentUpgradeValues = optionsByRarity[rarityClass][upgradeId].statUpgradeValues;
        texts[0].text = optionsByRarity[rarityClass][upgradeId].name;
        texts[1].text = optionsByRarity[rarityClass][upgradeId].description;

        //Fejlesztesi opciohoz tartozo kep megjelenitese
        image.sprite = optionsByRarity[rarityClass][upgradeId].imgSrc;

        Canvas.ForceUpdateCanvases();
        texts[0].ForceMeshUpdate();

        animator.SetTrigger("Flip");

        currentCoroutine = StartCoroutine(AnimateTitle());
    }

    void ApplySelected()
    {
        if (currentUpgradeValues == null || currentUpgradeValues.Count == 0)
            return;

        foreach(StatUpgradeValue upgrade in currentUpgradeValues)
        {
            player.AddBoostByName(upgrade.stat, upgrade.value);
        }

        UIManager.DropboxScreenEnd();
    }

    IEnumerator AnimateTitle()
    {
        titleRectTransform.anchoredPosition = new Vector2(0, titleRectTransform.anchoredPosition.y);

        yield return _TitleAnimationStartDelay;
        
        while (titleRectTransform.rect.width > titleMaskRectTransform.rect.width)
        {
            yield return MoveTitleTo(-(titleRectTransform.rect.width - titleMaskRectTransform.rect.width));
            
            yield return _TitleEndWaitTime;

            yield return MoveTitleTo(0);

            yield return _TitleEndWaitTime;
        }
    }

    IEnumerator MoveTitleTo(float xPos)
    {
        while (Math.Abs(texts[0].rectTransform.anchoredPosition.x - xPos) > 0.5f )
        {
            Vector2 position = texts[0].rectTransform.anchoredPosition;

            position.x = Mathf.MoveTowards(
                position.x,
                xPos,
                TitleMoveSpeed * Time.unscaledDeltaTime
            );

            texts[0].rectTransform.anchoredPosition = position;

            yield return null;
        }

        Vector2 finalPosition = texts[0].rectTransform.anchoredPosition;
        finalPosition.x = xPos;
        texts[0].rectTransform.anchoredPosition = finalPosition;
    }
}
