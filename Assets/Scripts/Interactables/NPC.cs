using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : Interactor
{
    public bool canReceiveGift;
    public int giftsThisWeek;

    public List<string> likedGifts;
    public List<string> lovedGifts;

    private void Start()
    {
        base.Start();
        giftsThisWeek = 0;
    }
    public new void OnMouseDown()
    {
        base.OnMouseDown();

        if (farmer.currentItemFull != null)
        {
            if (canReceiveGift && giftsThisWeek < 2)
            {
                Debug.Log("Gave gift of " + farmer.currentItemFull + " to: " + name);
                giftsThisWeek++;
            }
        }
    }
}
