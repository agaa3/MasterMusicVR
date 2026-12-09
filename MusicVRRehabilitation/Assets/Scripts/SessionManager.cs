using UnityEngine;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance;

    [Header("Note Prefab")]
    public GameObject noteSpherePrefab;

    [Header("Rhythm Settings")]
    [Tooltip("Beats per minute. e.g., 60 = 1 note per second")]
    public float bpm = 60f;
    public bool isRunning = true;

    [Header("Lanes & Layout")]
    [Range(3, 8)]
    public int numberOfLanes = 5;

    [Tooltip("Total horizontal width across all lanes (in meters).")]
    public float totalReachWidth = 0.8f; // ~80 cm comfortable arm span

    [Tooltip("Starting distance (depth) from player.")]
    public float spawnDistanceZ = 1.6f;

    [Tooltip("Starting height above floor/desk.")]
    public float spawnHeightY = 1.3f;

    [Tooltip("Z-position where the note passes the patient's hand.")]
    public float targetHitZ = 0.5f;

    [Header("Musical Scale (Optional)")]
    [Tooltip("Add audio clips ordered from lowest pitch (Lane 0) to highest pitch (Lane N-1)")]
    public AudioClip[] laneNotes;

    private float timer = 0f;
    private int lastLane = -1;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Pull target BPM from ExperimentManager if available
        if (ExperimentManager.Instance != null)
        {
            bpm = ExperimentManager.Instance.targetBPM;
        }
    }

    private void Update()
    {
        if (!isRunning || noteSpherePrefab == null) return;

        // Calculate time per beat: 60 / BPM (e.g., 60 BPM -> 1.0 second per beat)
        float beatInterval = 60f / bpm;
        timer += Time.deltaTime;

        if (timer >= beatInterval)
        {
            timer = 0f;
            SpawnRandomNote();
        }
    }

    private void SpawnRandomNote()
    {
        // Pick a random lane, avoiding repeating the exact same lane twice in a row
        int randomLane = Random.Range(0, numberOfLanes);
        if (randomLane == lastLane && numberOfLanes > 1)
        {
            randomLane = (randomLane + 1) % numberOfLanes;
        }
        lastLane = randomLane;

        // Calculate X position for the lane
        float laneX = GetLanePositionX(randomLane);

        // Calculate spawn position in front and above the player
        Vector3 spawnPos = new Vector3(laneX, spawnHeightY, spawnDistanceZ);

        // Instantiate note
        GameObject newNote = Instantiate(noteSpherePrefab, spawnPos, Quaternion.identity);
        NoteSphere noteScript = newNote.GetComponent<NoteSphere>();

        if (noteScript != null)
        {
            noteScript.pitchIndex = randomLane;

            // Assign audio clip mapped to this specific lane/pitch
            if (laneNotes != null && laneNotes.Length > randomLane)
            {
                noteScript.noteSound = laneNotes[randomLane];
            }
        }
    }

    public float GetLanePositionX(int laneIndex)
    {
        // If CalibrationManager is active, use calibrated boundaries:
        if (CalibrationManager.Instance != null && CalibrationManager.Instance.maxX > CalibrationManager.Instance.minX)
        {
            return CalibrationManager.Instance.GetLanePositionX(laneIndex, numberOfLanes);
        }

        // Fallback default: Centered around X = 0
        float halfWidth = totalReachWidth / 2f;
        float step = totalReachWidth / (numberOfLanes - 1);
        return -halfWidth + (laneIndex * step);
    }

    // Visual Gizmos in Unity Editor to preview lane positions
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        for (int i = 0; i < numberOfLanes; i++)
        {
            float x = GetLanePositionX(i);
            Vector3 start = new Vector3(x, spawnHeightY, spawnDistanceZ);
            Vector3 end = new Vector3(x, spawnHeightY - 0.4f, targetHitZ);
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(start, 0.05f);
            Gizmos.DrawWireSphere(end, 0.04f);
        }
    }
}