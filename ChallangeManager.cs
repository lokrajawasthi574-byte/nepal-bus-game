using UnityEngine;
using UnityEngine.UI;

public class ChallengeManager : MonoBehaviour
{
    [Header("🏁 UI Elements")]
    public Text timerText;
    public Text checkpointText;
    public Text resultText;

    [Header("⚙️ Challenge Settings")]
    public int totalCheckpoints = 5;
    public float timeLimit = 120f;

    private int currentCheckpoint = 0;
    private float elapsedTime = 0f;
    private bool isChallengeActive = true;

    void Update()
    {
        if (isChallengeActive)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
            if (elapsedTime >= timeLimit) ChallengeFailed();
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            float timeLeft = timeLimit - elapsedTime;
            int minutes = Mathf.FloorToInt(timeLeft / 60);
            int seconds = Mathf.FloorToInt(timeLeft % 60);
            timerText.text = "Time: " + string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBus") && isChallengeActive)
        {
            currentCheckpoint++;
            if (checkpointText != null)
                checkpointText.text = "Checkpoint: " + currentCheckpoint + "/" + totalCheckpoints;
            if (currentCheckpoint >= totalCheckpoints) ChallengeComplete();
        }
    }

    void ChallengeComplete()
    {
        isChallengeActive = false;
        if (resultText != null)
        {
            resultText.text = "🏆 Challenge Won!\nTime: " + Mathf.FloorToInt(elapsedTime) + "s";
            resultText.color = Color.green;
        }
    }

    void ChallengeFailed()
    {
        isChallengeActive = false;
        if (resultText != null)
        {
            resultText.text = "❌ Time Up! Failed.";
            resultText.color = Color.red;
        }
    }
} 
