using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    private const float MIN_INTENSITY = 0;

    [SerializeField, Min(0.01f)] private float _flickeringSpeed = 1f;
    [SerializeField] private float _flickeringOffest;
    [SerializeField] private AnimationCurve _flickeringScenario;

    private Light _lightSource;
    private float _baseIntensity;

    private void Start()
    {
        _lightSource = GetComponent<Light>();
        _baseIntensity = _lightSource.intensity;
    }
    private void Update() => LightFlickering();

    private void LightFlickering()
    {
        if (!_lightSource.enabled) return;

        float value = Mathf.Repeat(Time.time * _flickeringSpeed + _flickeringOffest, 1f);
        float curveValue = _flickeringScenario.Evaluate(value);

        float intensity = Mathf.Lerp(MIN_INTENSITY, _baseIntensity, curveValue);

        _lightSource.intensity = intensity;
    }
}