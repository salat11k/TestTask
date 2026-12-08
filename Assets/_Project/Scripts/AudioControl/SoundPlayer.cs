using AYellowpaper.SerializedCollections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<int, AudioClip> _soundsToPlay;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private bool _playOnAwake = false;

    private void Start()
    {
        _audioSource ??= GetComponent<AudioSource>();
        _audioSource.playOnAwake = _playOnAwake;
        _audioSource.loop = false;

        if (_playOnAwake)
            Play(0);
    }

    public void Play(int id)
    {
        if (_soundsToPlay.TryGetValue(id, out var clip))
        {
            _audioSource.clip = clip;
            _audioSource.Play();
        }
        else
            Debug.LogError("[ERR] -- Cant to find audio clip with this id!");
    }
}
