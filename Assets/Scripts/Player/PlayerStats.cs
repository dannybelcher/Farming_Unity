using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private int[] level = { 0, 250, 750, 1500, 2500, 3750, 5250, 7000, 9000, 11250, 15000 };

    public float health;
    public float stamina;

    public float healthCurrent;
    public float staminaCurrent;

    public int farming;
    public int farmingExp;

    public int logging;
    public int loggingExp;
    public int mining;
    public int miningExp;
    public int fishing;
    public int fishingExp;

    public int attack;
    public int defense;

    private void Update()
    {
        farming = CalculateLevel(farmingExp);
    }
    public int CalculateLevel(int experience)
    {
        int currentLevel = 0;
        int levelsGained = 0;

        for (int i = 0; i < level.Length; i++)
        {
            if (experience >= level[i])
            {
                currentLevel = i;
                levelsGained++;
            }
        }
        return currentLevel;
    }

}
