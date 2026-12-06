using NaughtyAttributes;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitcher : MonoBehaviour
{
    [SerializeField] private List<Light> _lightSources;
    [SerializeField] private bool _isFlickering;
    [AllowNesting, ShowIf("_isFlickering"),SerializeField,Min(0.01f)] private float _flickeringSpeed = 1f;
    [AllowNesting,ShowIf("_isFlickering"),SerializeField] private AnimationCurve _flickeringScenario;

    private bool _enabled;
    private Coroutine _flickeringCoroutine;


    private void Start()
    {
        if(_lightSources == null || _lightSources.Count == 0)
            Debug.LogError("[ERR] --- Light sources is not setted!");
    }
    private void Update()
    {
        LightFlickering();
    }

    public void EnableLight()
    {
        if (_enabled) return;

        foreach (var light in _lightSources)
            light.enabled = true;

        _enabled = true;
    }
    public void DisableLight()
    {
        if (!_enabled) return;

        foreach (var light in _lightSources)
            light.enabled = false;

        _enabled = false;
    }

    private void LightFlickering()
    {
        if (!_isFlickering || !_enabled)
        {
            if (_flickeringCoroutine != null)
            {
                StopCoroutine(_flickeringCoroutine);
                _flickeringCoroutine = null;
            }
        }
        else
        {
            if (_flickeringCoroutine == null)
                _flickeringCoroutine = StartCoroutine(ProcessFlickering());
        }

    }
    private IEnumerator ProcessFlickering()
    {
        float progress = 0;

        while(progress < 1)
        {
            progress += Time.deltaTime * _flickeringSpeed;

            foreach (var lightSource in _lightSources)
                lightSource.intensity = _flickeringScenario.Evaluate(_flickeringSpeed);

            yield return null;
        }
    }
}
