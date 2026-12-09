using UnityEngine;

public class NoteSphere : MonoBehaviour
{
    [Header("Note Properties")]
    public int pitchIndex;
    public AudioClip noteSound;
    public GameObject shatterParticlePrefab;

    [Header("Movement Settings")]
    public Vector3 moveDirection = new Vector3(0, -0.6f, -1.0f); // Moves slightly down and toward player
    public float speed = 1.2f;
    public float missThresholdZ = 0.25f; // Past the player's chest/reach depth

    private bool isProcessed = false;

    private void Start()
    {
        // Normalize direction so speed is consistent
        moveDirection = moveDirection.normalized;
    }

    private void Update()
    {
        // Continuously translate downward and toward the patient
        transform.position += moveDirection * (speed * Time.deltaTime);

        // Check if the note passed the player without being touched
        if (!isProcessed && transform.position.z <= missThresholdZ)
        {
            HandleTargetMiss();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RehabHand") && !isProcessed)
        {
            isProcessed = true;
            HandleTargetHit();
        }
    }

    private void HandleTargetHit()
    {
        // 1. VISUAL FEEDBACK (Shatter effect)
        if (shatterParticlePrefab != null)
        {
            Instantiate(shatterParticlePrefab, transform.position, Quaternion.identity);
        }

        // 2. AUDIO FEEDBACK (Condition A only)
        if (ExperimentManager.Instance == null || ExperimentManager.Instance.currentCondition == StudyCondition.VR_WithMusic)
        {
            if (noteSound != null)
            {
                AudioSource.PlayClipAtPoint(noteSound, transform.position, 1.0f);
            }
        }

        // 3. RESEARCH LOGGING
        if (MetricsLogger.Instance != null)
        {
            MetricsLogger.Instance.LogHitEvent(pitchIndex, transform.position, true);
        }

        Destroy(gameObject);
    }

    public void HandleTargetMiss()
    {
        if (isProcessed) return;
        isProcessed = true;

        if (MetricsLogger.Instance != null)
        {
            MetricsLogger.Instance.LogHitEvent(pitchIndex, transform.position, false);
        }

        Destroy(gameObject);
    }
}