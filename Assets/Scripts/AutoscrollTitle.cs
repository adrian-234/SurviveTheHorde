using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class AutoscrollTitle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] protected float moveSpeed, animationStartDelay, endWaitTime;

    [Header("Optionals")]
    [SerializeField] private RectTransform title;
    [SerializeField] private RectTransform titleMask;

    private WaitForSecondsRealtime _TitleEndWaitTime, _TitleAnimationStartDelay;
    private bool pointerIn;

    void Start()
    {   
        if (title == null) title = transform.Find("Title/Mask/TitleText").GetComponent<RectTransform>();
        if (titleMask == null) titleMask = transform.Find("Title/Mask").GetComponent<RectTransform>();

        _TitleAnimationStartDelay = new(animationStartDelay);
        _TitleEndWaitTime = new(endWaitTime);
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
        title.anchoredPosition = new Vector2(0, title.anchoredPosition.y);

        yield return _TitleAnimationStartDelay;
        
        while (title.rect.width > titleMask.rect.width && pointerIn)
        {
            yield return MoveTitleTo(-(title.rect.width - titleMask.rect.width));
            
            yield return _TitleEndWaitTime;

            yield return MoveTitleTo(0);

            yield return _TitleAnimationStartDelay;
        }
    }

    IEnumerator MoveTitleTo(float xPos)
    {
        while (Math.Abs(title.anchoredPosition.x - xPos) > 0.5f )
        {
            Vector2 position = title.anchoredPosition;

            position.x = Mathf.MoveTowards(
                position.x,
                xPos,
                moveSpeed * Time.unscaledDeltaTime
            );

            title.anchoredPosition = position;

            yield return null;
        }

        Vector2 finalPosition = title.anchoredPosition;
        finalPosition.x = xPos;
        title.anchoredPosition = finalPosition;
    }
}
