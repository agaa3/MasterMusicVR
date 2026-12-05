using UnityEngine;

public class NoteSphere : MonoBehaviour
{
    public int pitchIndex;
    public AudioClip noteSound;
    public GameObject shatterParticlePrefab;

    private bool isProcessed = false;

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger if collided with the patient's tracked hand
        if (other.CompareTag("RehabHand") && !isProcessed)
        {
            isProcessed = true;
            HandleTargetHit();
        }
    }

    private void HandleTargetHit()
    {
        // 1. VISUAL FEEDBACK (Identical in both Condition A and B)
        Instantiate(shatterParticlePrefab, transform.position, Quaternion.identity);

        // 2. AUDIO FEEDBACK (Condition A ONLY)
        if (ExperimentManager.Instance.currentCondition == StudyCondition.VR_WithMusic)
        {
            AudioSource.PlayClipAtPoint(noteSound, transform.position, 1.0f);
        }

        // 3. LOGGING
        MetricsLogger.Instance.LogHitEvent(pitchIndex, transform.position, true);

        // Remove note
        Destroy(gameObject);
    }

    // Call if note falls below reachable plane without being touched
    public void HandleTargetMiss()
    {
        if (!isProcessed)
        {
            isProcessed = true;
            MetricsLogger.Instance.LogHitEvent(pitchIndex, transform.position, false);
            Destroy(gameObject);
        }
    }
}
