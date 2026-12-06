using DG.Tweening;
using NaughtyAttributes;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupControlller : MonoBehaviour
{
    [SerializeField]private CanvasGroup _canvasGroup;
    private bool _enabled = false;
    private Tween _tween;

    private void Awake() => _canvasGroup ??= GetComponent<CanvasGroup>();
    private void OnDestroy() => _tween.Kill();


    [Button]
    public void Enable()
    {
        if (_enabled || _canvasGroup == null) return;

        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;

        _enabled = true;
    }
    [Button]
    public void Disable()
    {
        if (!_enabled || _canvasGroup == null) return;

        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        _enabled = false;
    }
    public void Enable(float animationDuration = 0.5f)
    {
        if( _enabled) return;

        _tween = _canvasGroup.DOFade(1, animationDuration);
        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;

        _enabled = true;
    }
    public void Disable(float animationDuration = 0.5f)
    {
        if (!_enabled) return;

        _tween = _canvasGroup.DOFade(0, animationDuration);
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        _enabled = false;
    }
}
