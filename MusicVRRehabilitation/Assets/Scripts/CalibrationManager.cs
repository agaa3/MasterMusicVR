using UnityEngine;

public class CalibrationManager : MonoBehaviour
{
    public static CalibrationManager Instance;

    public Transform trackedHand; // Reference to the patient's paretic palm/wrist

    public float minX { get; private set; } // Leftmost reach boundary
    public float maxX { get; private set; } // Rightmost reach boundary
    public float targetHeight { get; private set; } // Comfortable chest/table height

    // Call this to record boundaries
    public void SetLeftBoundary() => minX = trackedHand.position.x;
    public void SetRightBoundary() => maxX = trackedHand.position.x;
    public void SetRestingHeight() => targetHeight = trackedHand.position.y;

    // Helper to calculate X-coordinate for a given note pitch (0 = lowest, N = highest)
    public float GetLanePositionX(int pitchIndex, int totalPitches)
    {
        float normalized = (float)pitchIndex / (totalPitches - 1);
        return Mathf.Lerp(minX, maxX, normalized);
    }
}