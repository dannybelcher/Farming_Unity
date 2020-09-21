using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FishingGame : MonoBehaviour
{
    public int number;

    public float timer;

    public bool caughtFish;

    public int fishBar;
    public int maxFishBar;

    public FishSprite fishSprite;
    private void Start()
    {
        fishSprite = GetComponentInChildren<FishSprite>();
        maxFishBar = 5;
    }
    private void Update()
    {
        if (timer > 0 && fishSprite.bar >= maxFishBar)
        {
            caughtFish = true;
        }
        else if (timer <= 0 && fishSprite.bar < maxFishBar)
        {
            caughtFish = false;
        }
        Countdown();

        if (Input.GetKeyDown(KeyCode.X))
        {
            fishBar++;
        }
    }
    private void OnEnable()
    {
        timer = 10.0f;
        caughtFish = false;
}
    public void Countdown()
    {
        if(timer > 0)
            timer -= 3 * Time.deltaTime;
    }
}
