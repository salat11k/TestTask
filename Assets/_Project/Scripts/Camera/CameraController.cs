using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineInputAxisController))]
public class CameraController : MonoBehaviour
{
    [SerializeField] private CameraSettings _cameraSettings;

    [Header("Components")]
    [SerializeField] private Transform _playerOrientation;


    private void Start()
    {
        if (_playerOrientation == null)
            Debug.LogError("[ERR] --- Player Transform is null!");

        Initalize();
    }
    private void Update()
    {
        _playerOrientation.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
    }

    private void Initalize()
    {
        var inputControll = GetComponent<CinemachineInputAxisController>();

        //Перебираем контроллеры и задаём для каждого чувствительность
        //В случае с контроллером отвечающим за поворот по Y нужно умножить на -1, чтобы не было инвертации
        foreach (var controller in inputControll.Controllers)
        {
            if (controller.Name == "Look Y (Tilt)")
            {
                if (_cameraSettings.InvertY)
                    controller.Input.Gain = _cameraSettings.VerticalSensitivity;
                else
                    controller.Input.Gain = -_cameraSettings.VerticalSensitivity;
            }
            else
            {
                controller.Input.Gain = _cameraSettings.HorizontalSensitivity;
            }
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
