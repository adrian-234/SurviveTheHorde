using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public abstract class GenericCardController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] protected float TitleMoveSpeed, TitleAnimationStartDelay, TitleEndWaitTime;

    //Kulso adatok
    protected static GenericPlayer player;
    protected static UIManager UIManager;

    //Sajat UI elemek
    protected Animator animator;
    protected TextMeshProUGUI[] texts;
    protected RectTransform titleRectTransform, titleMaskRectTransform;
    protected Image image, titleBg, divider;

    //Egyebek
    protected bool missedStart = false;
    protected WaitForSecondsRealtime _TitleEndWaitTime, _TitleAnimationStartDelay;
    protected Coroutine currentCoroutine;

    void Start()
    {
        InstantiateStaticFields();

        InstantiateFields();

        if (missedStart) RefreshCard();
    }

    protected virtual void InstantiateStaticFields()
    {
        if (!player || !UIManager)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<GenericPlayer>();
            UIManager = FindAnyObjectByType<UIManager>();
        }
    }

    protected virtual void InstantiateFields()
    {
        texts = GetComponentsInChildren<TextMeshProUGUI>();
        titleRectTransform = texts[0].gameObject.GetComponent<RectTransform>();
        titleMaskRectTransform = transform.Find("Title/Mask").GetComponent<RectTransform>();
        
        Image[] images = gameObject.GetComponentsInChildren<Image>();
        titleBg = images[1];
        image = images[5];
        divider = images[6];

        animator = gameObject.GetComponent<Animator>();

        _TitleAnimationStartDelay = new(TitleAnimationStartDelay);
        _TitleEndWaitTime = new(TitleEndWaitTime);

        gameObject.GetComponent<Button>().onClick.AddListener(ApplySelected);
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

    public abstract void RefreshCard();

    protected abstract void ApplySelected();

    protected IEnumerator AnimateTitle()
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
