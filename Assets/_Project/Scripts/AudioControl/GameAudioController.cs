using System;
using UnityEngine;
using UnityEngine.Audio;

public class GameAudioController :IEventReceiver<MusicVolumeChangedSignal>,IEventReceiver<SoundsVolumeChangedSignal>,IDisposable
{
    private EventBus _eventBus;
    private AudioMixer _mixer;

    public string Id => "GameAudioController";

    public GameAudioController(EventBus eventBus,AudioMixer mixer)
    {
        if (mixer == null)
        {
            Debug.LogError("[ERR] -- Audio mixer is null!");
            return;
        }

        _mixer = mixer;
        _eventBus = eventBus;
        _eventBus.Register((IEventReceiver<MusicVolumeChangedSignal>)this);
        _eventBus.Register((IEventReceiver<SoundsVolumeChangedSignal>)this);
    }

    public void OnEvent(MusicVolumeChangedSignal @event)
    {
        SetVolume("MusicVolume", @event.Volume);
    }
    public void OnEvent(SoundsVolumeChangedSignal @event)
    {
        SetVolume("SoundsVolume", @event.Volume);
    }
    public void Dispose()
    {
        _eventBus.Unregister((IEventReceiver<MusicVolumeChangedSignal>)this);
        _eventBus.Unregister((IEventReceiver<SoundsVolumeChangedSignal>)this);
    }

    private void SetVolume(string groupName, float value)
    {
        float clamped = Mathf.Clamp(value, 0.0001f, 1f);
        float db = Mathf.Log10(clamped) * 20f;
        db = Mathf.Max(db, -80f);

        _mixer.SetFloat(groupName, db);
    }
}
