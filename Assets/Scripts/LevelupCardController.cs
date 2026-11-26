using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class LevelupCardController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float TitleMoveSpeed, TitleAnimationStartDelay, TitleEndWaitTime;

    //Kulso adatok
    private static GenericPlayer player;
    private static UIManager UIManager;
    private static LevelUpOptions options;

    //Sajat UI elemek
    private Animator animator;
    private TextMeshProUGUI[] texts;
    private RectTransform titleRectTransform, titleMaskRectTransform;
    private Image image, titleBg, divider;

    //Egyebek
    private GenericPlayer.UpgradableStats currentUpgrade;
    private int currentUpgradeValue;
    private bool missedStart = false;
    private WaitForSecondsRealtime _TitleEndWaitTime, _TitleAnimationStartDelay;
    private Coroutine currentCoroutine;

    void Start()
    {
        if (!player)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<GenericPlayer>();
            UIManager = FindFirstObjectByType<UIManager>();
            options = GameObject.Find("LevelUpOptions").GetComponent<LevelUpOptions>();
        }
        
        texts = GetComponentsInChildren<TextMeshProUGUI>();
        titleRectTransform = texts[0].gameObject.GetComponent<RectTransform>();
        titleMaskRectTransform = transform.Find("Title/Mask").GetComponent<RectTransform>();

        Image[] images = GetComponentsInChildren<Image>();
        titleBg = images[1];
        image = images[8];
        divider = images[9];

        animator = GetComponent<Animator>();

        _TitleAnimationStartDelay = new(TitleAnimationStartDelay);
        _TitleEndWaitTime = new(TitleEndWaitTime);

        GetComponent<Button>().onClick.AddListener(ApplySelected);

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

        int upgradeId = UnityEngine.Random.Range(0, options.options.Count);
        int rarity = UnityEngine.Random.Range(0, 100);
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

    void ApplySelected()
    {
        player.AddBoostByName(currentUpgrade, currentUpgradeValue);

        UIManager.LevelUpScreenEnd();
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
            // float moveSpeed = (xPos - titleRectTransform.anchoredPosition.x) * TitleMoveSpeed * Time.deltaTime;
            // texts[0].transform.Translate(moveSpeed,0,0);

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
