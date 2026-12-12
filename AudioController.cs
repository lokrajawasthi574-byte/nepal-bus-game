using UnityEngine;

public class AudioController : MonoBehaviour
{
    [Header("🔊 Audio Sources")]
    public AudioSource engineSound, hornSound;
    public AudioClip hornClip;
   
    [Header("🎵 Sound Settings")]
    public float minPitch = 0.8f, maxPitch = 2.5f;

    void Start()
    {
        if (engineSound != null)
        {
            engineSound.loop = true;
            engineSound.Play();
        }
    }

    public void UpdateEngineSound(float currentSpeed, float maxSpeed)
    {
        if (engineSound != null)
        {
            float pitch = Mathf.Lerp(minPitch, maxPitch, currentSpeed / maxSpeed);
            engineSound.pitch = pitch;
            engineSound.volume = Mathf.Clamp01(Mathf.Abs(Input.GetAxis("Vertical")) + 0.3f);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H) && hornSound != null && hornClip != null)
        {
            hornSound.PlayOneShot(hornClip);
        }
    }
} 
