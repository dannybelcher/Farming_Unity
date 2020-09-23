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
    public bool endGame;
    private void Start()
    {
        fishSprite = GetComponentInChildren<FishSprite>();
        maxFishBar = 5;
    }
    private void Update()
    {
        if (fishSprite.endGame)
        {
            caughtFish = fishSprite.caught;
            this.endGame = true;
        }
    }
    private void OnEnable()
    {
        endGame = false;
        caughtFish = false;
    }
}
