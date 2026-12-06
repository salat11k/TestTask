using NaughtyAttributes;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitcher : MonoBehaviour
{
    [SerializeField] private List<Light> _lightSources;

    private bool _enabled = true;

    private void Start()
    {
        if(_lightSources == null || _lightSources.Count == 0)
            Debug.LogError("[ERR] --- Light sources is not setted!");
    }

    [Button]
    public void EnableLight()
    {
        if (_enabled || _lightSources.Count == 0) return;

        foreach (var light in _lightSources)
            light.enabled = true;

        _enabled = true;
    }
    [Button]
    public void DisableLight()
    {
        if (!_enabled || _lightSources.Count == 0) return;

        foreach (var light in _lightSources)
            light.enabled = false;

        _enabled = false;
    }

    public void SwitchLightState()
    {
        if (_enabled)
            DisableLight();
        else
            EnableLight();
    }
}
