using UnityEngine;
using UnityEngine.UI;

public class SleeperSystem : MonoBehaviour
{
    [Header("🛏️ Sleeper Settings")]
    public Light[] interiorLights;
    public Light[] exteriorLights;
    public Text modeText;
    public Button toggleModeButton;

    private bool isNightMode = false;

    void Start()
    {
        if (toggleModeButton != null)
            toggleModeButton.onClick.AddListener(ToggleSleeperMode);
    }

    public void ToggleSleeperMode()
    {
        isNightMode = !isNightMode;
        if (isNightMode)
        {
            foreach (Light l in interiorLights) if (l != null) l.intensity = 0.2f;
            foreach (Light l in exteriorLights) if (l != null) l.enabled = true;
            if (modeText != null) modeText.text = "🌙 Night Mode";
        }
        else
        {
            foreach (Light l in interiorLights) if (l != null) l.intensity = 1.0f;
            foreach (Light l in exteriorLights) if (l != null) l.enabled = false;
            if (modeText != null) modeText.text = "☀️ Day Mode";
        }
    }
} 
