using UnityEngine;

public struct MusicVolumeChangedSignal:IEvent
{
    public float Volume { get; private set; }

    public MusicVolumeChangedSignal(float volume)
    {
        Volume = volume;
    }
}
