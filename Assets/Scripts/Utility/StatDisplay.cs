using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatDisplay : MonoBehaviour
{
    public Farmer farmer;

    public Image staminaDisplay;
    public TMP_Text staminaText;

    public Image healthDisplay;
    public TMP_Text healthText;

    public Gradient gradient;
    private void Update()
    {
        healthDisplay.fillAmount = farmer.healthCurrent / farmer.health;
        //healthText.text = farmer.healthCurrent.ToString();
        healthDisplay.color = ColorFromGradient(healthDisplay.fillAmount);

        staminaDisplay.fillAmount = farmer.staminaCurrent / farmer.stamina;
        //staminaText.text = farmer.staminaCurrent.ToString();
        staminaDisplay.color = ColorFromGradient(staminaDisplay.fillAmount);
    }
    Color ColorFromGradient(float value)
    {
        return gradient.Evaluate(value);
    }
}
