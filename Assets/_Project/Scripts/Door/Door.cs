using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Door Settings")]
    [HorizontalLine(color: EColor.Black)]
    [SerializeField] private int _maxOpenedDoorAngle = 75;
    [SerializeField] private float _openDuration = 0.5f;
    [SerializeField] private float _clsoeDuration = 0.5f;

    [Header("Components")]
    [HorizontalLine(color: EColor.Black)]
    [SerializeField] private Transform _root;

    [Header("Audio")]
    [HorizontalLine(color: EColor.Black)]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _openClip;
    [SerializeField] private AudioClip _closeClip;

    private bool _opened = false;
    private Tween _tween;


    private void Start()
    {
        if (_root == null)
            Debug.LogError("[ERR] --- Door Root is NULL!");
        if(_audioSource == null)
            Debug.LogError("[ERR] --- AudioSource is NULL!");
        if(_openClip == null)
            Debug.LogError("[ERR] --- Open Clip is NULL!");
        if(_closeClip == null)
            Debug.LogError("[ERR] --- Close Clip is NULL!");
    }
    private void OnDestroy()
    {
        _tween.Kill();
    }

    public void Interact()
    {
        if (_opened)
            Close();
        else
            Open();
    }

    private void Open()
    {
        _tween = _root.transform.DOLocalRotate(new Vector3(0,_maxOpenedDoorAngle, 0), _openDuration);
        _audioSource.clip = _openClip;
        _audioSource.Play();
        _opened = true;
    }
    private void Close()
    {
        _tween = _root.transform.DOLocalRotate(new Vector3(0, 0, 0), _clsoeDuration);
        _audioSource.clip = _closeClip;
        _audioSource.Play();
        _opened = false;
    }
}