using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatDisplay : MonoBehaviour
{
    public Farmer farmer;

    public Image staminaDisplay;
    public Image healthDisplay;

    private void Update()
    {
        healthDisplay.fillAmount = farmer.healthCurrent / farmer.health;
        staminaDisplay.fillAmount = farmer.staminaCurrent / farmer.stamina;
    }
}
