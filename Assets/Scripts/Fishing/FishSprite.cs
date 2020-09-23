using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FishSprite : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool mouseOver;

    public RectTransform fishingWindow;
    public RectTransform currentObj;
    public float speed;
    public float horizontalSpeedMultiplier = 1f;
    public float verticalSpeedMultiplier = -1f;

    public float bar;
    public float maxBar;
    public Image imageBar;

    public bool caught;
    public bool endGame;

    public Image sprite;

    void Start()
    {
        mouseOver = false;
        maxBar = 5f;
        bar = maxBar / 2f;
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
            sprite.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (currentObj.localPosition.x > fishingWindow.rect.width / 2)
        {
            horizontalSpeedMultiplier = Random.Range(-1f, 0f); // now start moving towards left
            sprite.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        if (mouseOver)
        {
            bar += Time.deltaTime * 5f;
            Debug.Log("up");
        }
        else if(!mouseOver)
        {
            bar -= Time.deltaTime * 2.5f;
            Debug.Log("down");
        }
        imageBar.fillAmount = bar / maxBar;

        if (bar >= maxBar)
        {
            caught = true;
            endGame = true;
        }
        else if (bar <= 0)
        {
            caught = false;
            endGame = true;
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
        bar = maxBar / 2;

        mouseOver = false;
        caught = false;
        endGame = false;
    }
}
