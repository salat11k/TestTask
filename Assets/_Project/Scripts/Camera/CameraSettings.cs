using UnityEngine;

[CreateAssetMenu(fileName = "CameraSettings", menuName = "Configs/CameraSettings")]
public class CameraSettings : ScriptableObject
{
    [SerializeField,Min(0.1f)] private float _verticalSensitivity = 5;
    [SerializeField, Min(0.1f)] private float _horizontalSensitivity = 5;
    [SerializeField] private bool _invertY = false;

    public float VerticalSensitivity => _verticalSensitivity;
    public float HorizontalSensitivity => _horizontalSensitivity;
    public bool InvertY => _invertY;
}
