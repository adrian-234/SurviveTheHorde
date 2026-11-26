using System;
using UnityEngine;

public class Dropbox : MonoBehaviour
{
    public event Action Destroyed;

    [SerializeField] private float openTime;
    [SerializeField] private float closeTime;
    private Material material;
    private float radius;
    private float openSpeed, closeSpeed;
    private bool open = false, close = false;
    private static UIManager UIManager;

    void Start()
    {
        if (!UIManager)
        {
            UIManager = FindFirstObjectByType<UIManager>();
        }

        material = GetComponent<SpriteRenderer>().material;
        material.SetFloat("_Fill", 1);
        radius = gameObject.transform.localScale.x;
        openSpeed = radius / openTime / radius;
        closeSpeed = radius / closeTime / radius;
    }

    void Update()
    {
        if (open)
        {
            material.SetFloat("_Fill", material.GetFloat("_Fill") - openSpeed * Time.deltaTime);
            if (material.GetFloat("_Fill") <= 0)
            {
                open = false;
                UIManager.DropboxScreen(gameObject.transform.parent.gameObject);
            }
        } else if (close)
        {
            material.SetFloat("_Fill", material.GetFloat("_Fill") + closeSpeed * Time.deltaTime);
            if (material.GetFloat("_Fill") >= 1)
            {
                close = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            open = true;
            close = false;
            material.SetFloat("_Active", 1f);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            open = false;
            close = true;
            material.SetFloat("_Active", 0f);
        }
    }

    private void OnDestroy()
    {
        Destroyed?.Invoke();
    }
}
