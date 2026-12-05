using System.IO;
using System.Text;
using UnityEngine;

public class MetricsLogger : MonoBehaviour
{
    public static MetricsLogger Instance;
    public Transform pareticHandTransform;

    private StringBuilder kinematicData = new StringBuilder();
    private string filePath;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        string filename = $"{ExperimentManager.Instance.patientID}_{ExperimentManager.Instance.currentCondition}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
        filePath = Path.Combine(Application.persistentDataPath, filename);

        // CSV Header
        kinematicData.AppendLine("Timestamp,Condition,Hand_X,Hand_Y,Hand_Z");
        InvokeRepeating(nameof(LogKinematics), 0.1f, 1f / 60f); // 60 Hz recording
    }

    private void LogKinematics()
    {
        if (pareticHandTransform == null) return;

        Vector3 pos = pareticHandTransform.position;
        kinematicData.AppendLine($"{Time.time:F3},{ExperimentManager.Instance.currentCondition},{pos.x:F4},{pos.y:F4},{pos.z:F4}");
    }

    public void LogHitEvent(int pitch, Vector3 notePos, bool success)
    {
        // Appends single discrete hit/miss occurrences
        kinematicData.AppendLine($"EVENT,{Time.time:F3},{(success ? "HIT" : "MISS")},Pitch:{pitch},Pos:{notePos.x:F3}|{notePos.y:F3}|{notePos.z:F3}");
    }

    private void OnApplicationQuit()
    {
        File.WriteAllText(filePath, kinematicData.ToString());
    }
}