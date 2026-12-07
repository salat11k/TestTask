using UnityEngine;

[CreateAssetMenu(fileName = "InspectionSystemConfig", menuName = "Game/InspectionSystemData")]
public class InspectionSystemData : ScriptableObject
{
    [field: SerializeField, Min(0.1f)] public float RotationSpeed { get; private set; } = 5f;
    [field: SerializeField, Min(0.01f)] public float DurationOfAnimation { get; private set; } = 0.5f;
    [field: SerializeField, Min(0.1f)] public float DistanceFromCamera { get; private set; } = 3f;

    [Header("Inspection Components")]
    [field:SerializeField] public Quaternion StartInpectRotation { get; private set; }
}
