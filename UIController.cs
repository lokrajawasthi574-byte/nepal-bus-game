using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("📊 UI Elements")]
    public Text speedText;
    public Text gearText;
    public Image speedometerNeedle;
   
    private int currentGear = 1;

    public void UpdateUI(float currentSpeed)
    {
        CalculateGear(currentSpeed);
       
        if (speedText != null)
        {
            speedText.text = Mathf.RoundToInt(currentSpeed) + " km/h";
        }

        if (gearText != null)
        {
            gearText.text = "Gear: " + currentGear;
        }

        if (speedometerNeedle != null)
        {
            float angle = Mathf.Lerp(-90, 90, currentSpeed / 90f);
            speedometerNeedle.rectTransform.localEulerAngles = new Vector3(0, 0, angle);
        }
    }

    void CalculateGear(float speed)
    {
        if (speed < 20) currentGear = 1;
        else if (speed < 40) currentGear = 2;
        else if (speed < 60) currentGear = 3;
        else if (speed < 80) currentGear = 4;
        else currentGear = 5;
    }
} 
