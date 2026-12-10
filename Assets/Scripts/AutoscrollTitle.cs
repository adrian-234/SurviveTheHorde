using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class AutoscrollTitle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] protected float TitleMoveSpeed, TitleAnimationStartDelay, TitleEndWaitTime;

    private RectTransform titleRectTransform, titleMaskRectTransform;
    private WaitForSecondsRealtime _TitleEndWaitTime, _TitleAnimationStartDelay;
    private bool pointerIn;

    void Start()
    {
        titleRectTransform = transform.Find("Title/Mask/TitleText").GetComponent<RectTransform>();
        titleMaskRectTransform = transform.Find("Title/Mask").GetComponent<RectTransform>();

        _TitleAnimationStartDelay = new(TitleAnimationStartDelay);
        _TitleEndWaitTime = new(TitleEndWaitTime);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerIn = true;
        StartCoroutine(AnimateTitle());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerIn = false;
    }

    protected IEnumerator AnimateTitle()
    {
        titleRectTransform.anchoredPosition = new Vector2(0, titleRectTransform.anchoredPosition.y);

        yield return _TitleAnimationStartDelay;
        
        while (titleRectTransform.rect.width > titleMaskRectTransform.rect.width && pointerIn)
        {
            yield return MoveTitleTo(-(titleRectTransform.rect.width - titleMaskRectTransform.rect.width));
            
            yield return _TitleEndWaitTime;

            yield return MoveTitleTo(0);

            yield return _TitleAnimationStartDelay;
        }
    }

    IEnumerator MoveTitleTo(float xPos)
    {
        while (Math.Abs(titleRectTransform.anchoredPosition.x - xPos) > 0.5f )
        {
            Vector2 position = titleRectTransform.anchoredPosition;

            position.x = Mathf.MoveTowards(
                position.x,
                xPos,
                TitleMoveSpeed * Time.unscaledDeltaTime
            );

            titleRectTransform.anchoredPosition = position;

            yield return null;
        }

        Vector2 finalPosition = titleRectTransform.anchoredPosition;
        finalPosition.x = xPos;
        titleRectTransform.anchoredPosition = finalPosition;
    }
}
