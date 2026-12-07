using DG.Tweening;
using NaughtyAttributes;
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Zenject;

public class InspectionSystem:IDisposable
{
    private readonly InspectionSystemData _config;
    private readonly Transform _inspectionPosition;

    private bool _isInspecting;
    private InventoryItemComponent _inspectedItem;
    private Sequence _startInspectingSequence;
    private Sequence _leaveInspectingSequence;
    private Vector3 _startItemPosition;
    private Quaternion _startItemRotation;


    public InspectionSystem(InspectionSystemData config,Transform inspectionPosition)
    {
        _config = config;
        _inspectionPosition = inspectionPosition;
    }
    public void Dispose()
    {
        _startInspectingSequence?.Kill();
        _leaveInspectingSequence?.Kill();
    }


    public void StartInspect(InventoryItemComponent data)
    {
        if (_isInspecting || data == null) return;

        _inspectedItem = data;
        _isInspecting = true;


        _startItemPosition = _inspectedItem.transform.position;
        _startItemRotation = _inspectedItem.transform.rotation;

        SetUpStartInspectionAnimation();
        _startInspectingSequence.PlayForward();
    }
    public void StopInspecting()
    {
        if (!_isInspecting || _inspectedItem == null) return;

        _isInspecting = false;

        _startInspectingSequence?.Kill();

        _leaveInspectingSequence?.Kill();
        SetUpLeaveInspectionAnimation();
        _leaveInspectingSequence.PlayForward();

        _inspectedItem = null;
    }
    public void HandleObjectRotation(Vector2 inputDelta)
    {
        if (!_isInspecting) return;

        Vector2 delta = inputDelta * _config.RotationSpeed * Time.deltaTime;

        Quaternion deltaRot = Quaternion.AngleAxis(-delta.x, _inspectionPosition.up) * Quaternion.AngleAxis(delta.y, _inspectionPosition.right);

        _inspectedItem.transform.rotation = deltaRot * _inspectedItem.transform.rotation;
    }
    public void OnItemPickedUp()
    {
        StopInspecting();
        _leaveInspectingSequence?.Kill();
    }
    private void SetUpStartInspectionAnimation()
    {
        _startInspectingSequence?.Kill();
        _startInspectingSequence = DOTween.Sequence();

        Vector3 targetPosition = _inspectionPosition.position
                       + _inspectionPosition.forward * _config.DistanceFromCamera;

        _startInspectingSequence.Append(
            _inspectedItem.transform.DOMove(targetPosition, _config.DurationOfAnimation));
        _startInspectingSequence.Join(
            _inspectedItem.transform.DORotateQuaternion(_config.StartInpectRotation, _config.DurationOfAnimation));
    }
    private void SetUpLeaveInspectionAnimation()
    {
        _leaveInspectingSequence?.Kill();
        _leaveInspectingSequence = DOTween.Sequence();

        _leaveInspectingSequence.Append(
            _inspectedItem.transform.DOMove(_startItemPosition, _config.DurationOfAnimation));
        _leaveInspectingSequence.Join(
            _inspectedItem.transform.DORotateQuaternion(_startItemRotation, _config.DurationOfAnimation));
    }
}
