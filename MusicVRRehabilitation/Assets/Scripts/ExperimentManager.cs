using UnityEngine;

public enum StudyCondition
{
    VR_WithMusic,    // Mode A: Visual shatter + Melodic audio playback
    VR_WithoutMusic  // Mode B: Visual shatter ONLY (completely silent target striking)
}

public class ExperimentManager : MonoBehaviour
{
    public static ExperimentManager Instance;

    [Header("Session Configuration")]
    public string patientID = "P01";
    public StudyCondition currentCondition = StudyCondition.VR_WithMusic;
    public float targetBPM = 60f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}