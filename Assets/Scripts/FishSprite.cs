using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FishSprite : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private bool mouseOver = false;

    public RectTransform fishingWindow;
    public RectTransform currentObj;
    public float speed;
    public float horizontalSpeedMultiplier = 1f;
    public float verticalSpeedMultiplier = -1f;

    public float bar;

    void Start()
    {
        currentObj = gameObject.GetComponent<RectTransform>();
        fishingWindow = GameObject.Find("FishingMenu").GetComponent<RectTransform>();
    }
    void Update()
    {
        transform.Translate(horizontalSpeedMultiplier * speed, verticalSpeedMultiplier * speed, 0f);

        if (currentObj.localPosition.y > fishingWindow.rect.height / 2)
        {
            verticalSpeedMultiplier = Random.Range(-1f, 0f); // now start moving downward
        }

        if (currentObj.localPosition.y < -1 * (fishingWindow.rect.height / 2))
        {
            verticalSpeedMultiplier = Random.Range(0f, 1f); // now start moving upward
        }

        if (currentObj.localPosition.x < -1 * (fishingWindow.rect.height / 2))
        {
            horizontalSpeedMultiplier = Random.Range(0f, 1f); // now start moving towards right
        }

        if (currentObj.localPosition.x > fishingWindow.rect.width / 2)
        {
            horizontalSpeedMultiplier = Random.Range(-1f, 0f); // now start moving towards left
        }
        if (mouseOver)
        {
            bar += Time.deltaTime * 5;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOver = false;
    }
    private void OnEnable()
    {
        bar = 0f;
    }
}
