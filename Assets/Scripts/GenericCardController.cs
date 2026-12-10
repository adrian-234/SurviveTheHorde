using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public abstract class GenericCardController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //Kulso adatok
    protected static GenericPlayer player;
    protected static UIManager UIManager;

    //Sajat UI elemek
    protected Animator animator;
    protected TextMeshProUGUI[] texts;
    protected Image image, titleBg, divider;

    //Egyebek
    protected bool missedStart = false;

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
        // titleRectTransform = texts[0].gameObject.GetComponent<RectTransform>();
        // titleMaskRectTransform = transform.Find("Title/Mask").GetComponent<RectTransform>();
        
        Image[] images = gameObject.GetComponentsInChildren<Image>();
        titleBg = images[1];
        image = images[5];
        divider = images[6];

        animator = gameObject.GetComponent<Animator>();

        // _TitleAnimationStartDelay = new(TitleAnimationStartDelay);
        // _TitleEndWaitTime = new(TitleEndWaitTime);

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
}
