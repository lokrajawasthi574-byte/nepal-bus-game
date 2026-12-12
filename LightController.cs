using UnityEngine;

public class LightController : MonoBehaviour
{
    [Header("💡 Lights")]
    public Light[] headlights;
    public Light[] indicators;
   
    private bool lightsOn = false;
    private bool indicatorOn = false;
    private float indicatorTimer = 0f;

    void Update()
    {
        HandleHeadlights();
        HandleIndicators();
    }

    void HandleHeadlights()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            lightsOn = !lightsOn;
            foreach (Light light in headlights)
            {
                if (light != null) light.enabled = lightsOn;
            }
        }
    }

    void HandleIndicators()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            indicatorOn = !indicatorOn;
        }

        if (indicatorOn)
        {
            indicatorTimer += Time.deltaTime;
            bool blink = (indicatorTimer % 1f) < 0.5f;
            foreach (Light ind in indicators)
            {
                if (ind != null) ind.enabled = blink;
            }
        }
        else
        {
            foreach (Light ind in indicators)
            {
                if (ind != null) ind.enabled = false;
            }
        }
    }
} 
