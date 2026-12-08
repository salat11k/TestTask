using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class DelayedLight : MonoBehaviour
{
    [SerializeField, Min(0)] private float _delayBeforeSwitch;

    private Light _lightSource;

    private void Start()
    {
        _lightSource = GetComponent<Light>();
    }

    public void SwitchLight() => StartCoroutine(DelayedSwitch());

    private IEnumerator DelayedSwitch()
    {
        yield return new WaitForSeconds(_delayBeforeSwitch);

        _lightSource.enabled = !_lightSource.enabled;
    }
}
