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
    private void Start()
    {
        maxFishBar = 10;
    }
    private void Update()
    {
        if (timer > 0 && fishBar >= maxFishBar)
        {
            caughtFish = true;
        }
        else if (timer <= 0 && fishBar < maxFishBar)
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
        fishBar = 0;
        caughtFish = false;
}
    public void Countdown()
    {
        if(timer > 0)
            timer -= 3 * Time.deltaTime;
    }
}
