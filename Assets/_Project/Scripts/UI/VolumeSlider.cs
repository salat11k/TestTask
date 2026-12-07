using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private VolumeSliderType _volumeType;

    private Slider _slider;
    private EventBus _eventBus;

    [Inject]
    private void Construct(EventBus eventBus) => _eventBus = eventBus;

    private void Start()
    {
        _slider = GetComponent<Slider>();
        _slider.onValueChanged.AddListener(ChangeVolume);
        _slider.value = 1;
    }
    private void OnDestroy()
    {
        _slider.onValueChanged.RemoveListener(ChangeVolume);
    }

    private void ChangeVolume(float value)
    {
        switch (_volumeType)
        {
            case
            VolumeSliderType.MusicVolume:
                _eventBus.Invoke(new MusicVolumeChangedSignal(value));
                break;
            case
            VolumeSliderType.SoundsVolume:
                _eventBus.Invoke(new SoundsVolumeChangedSignal(value)); 
                break;
            default:
                Debug.LogError("[ERR] --- Signal for this type of slider isnt exist!");
                break;
        }
    }
}

public enum VolumeSliderType
{
    MusicVolume,
    SoundsVolume
}
