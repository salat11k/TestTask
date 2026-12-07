using AYellowpaper.SerializedCollections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<int, AudioClip> _soundsToPlay;
    [SerializeField] private AudioSource _audioSource;

    private void Start()
    {
        _audioSource ??= GetComponent<AudioSource>();
        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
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
