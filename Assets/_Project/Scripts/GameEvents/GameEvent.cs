
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

public class GameEvent : MonoBehaviour
{
    [Header("Event Settings")]
    [SerializeField] private EventType _eventType;

    [AllowNesting, ShowIf(nameof(_isTimedEvent))]
    [SerializeField, Min(0f)]
    private float _timeToTrigger;

    [AllowNesting, ShowIf(nameof(_isTimedEvent))]
    [SerializeField]
    private bool _loop;

    [Header("Actions")]
    [SerializeField] private UnityEvent _actionsToDo;

    [ShowNonSerializedField]
    private bool _alreadyExecuted;

    private float _timer;
    private bool _actionDone;
    private bool _playerInZone;

    private bool _isTimedEvent => _eventType == EventType.Time;
    private bool _isZoneDetectEvent => _eventType == EventType.ZoneDetect;
    private bool _isActionDoneEvent => _eventType == EventType.ActionDone;

    private void Start()
    {
        if (_isZoneDetectEvent || _isActionDoneEvent)
        {
            if (TryGetComponent(out Collider collider))
                collider.isTrigger = true;
            else
            {
                Debug.LogError("[ERR] --- Collider is missing!");

                enabled = false;
                return;
            }
        }

        if (_isTimedEvent)
            _timer = _timeToTrigger;
    }
    private void Update()
    {
        if (!_isTimedEvent || _alreadyExecuted)
            return;

        _timer -= Time.deltaTime;

        if (_timer <= 0f)
            ExecuteEvent();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        _playerInZone = true;

        TryExecuteZoneEvent();
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        _playerInZone = false;
    }
    private void OnValidate()
    {
        if (_isZoneDetectEvent || _isActionDoneEvent)
        {
            if (!TryGetComponent(out Collider _))
            {
                Debug.LogWarning(
                    $"[GameEvent] {name}: You should add a Collider!",
                    this
                );
            }
        }
    }

    private void TryExecuteZoneEvent()
    {
        if (_alreadyExecuted || !_playerInZone)
            return;

        if (_isZoneDetectEvent || (_isActionDoneEvent && _actionDone))
            ExecuteEvent();
    }
    private void ExecuteEvent()
    {
        if (_alreadyExecuted)
            return;

        _actionsToDo?.Invoke();

        if (_isTimedEvent && _loop)
        {
            _timer = _timeToTrigger;
            return;
        }

        _alreadyExecuted = true;

    }

    public void OnActionDone()
    {
        _actionDone = true;

        TryExecuteZoneEvent();
    }
}
