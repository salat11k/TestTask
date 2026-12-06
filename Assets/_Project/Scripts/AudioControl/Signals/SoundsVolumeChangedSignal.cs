using UnityEngine;

public struct SoundsVolumeChangedSignal:IEvent
{
    public float Volume { get; private set; }

    public SoundsVolumeChangedSignal(float volume)
    {
        Volume = volume;
    }
}
