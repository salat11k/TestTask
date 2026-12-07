using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerClickHandler
{
    [SerializeField] private Image _itemIcon;

    [SerializeField, Min(1f)] private float _hoveredScale = 1f;
    [SerializeField, Min(0.01f)] private float _animationDuration = 1f;

    private Tween _slotAnimationTween;

    public event Action<InventorySlotView> OnClick;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _slotAnimationTween?.Kill();
        _slotAnimationTween = gameObject.transform.DOScale(_hoveredScale, _animationDuration);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        _slotAnimationTween?.Kill();
        _slotAnimationTween = gameObject.transform.DOScale(new Vector3(1, 1), _animationDuration);
    }

    public void SetSlotItem(Sprite objectSprite)
    {
        if (objectSprite == null)
        {
            ClearSlot();
            return;
        }

        _itemIcon.sprite = objectSprite;
        _itemIcon.color = new Color(255, 255, 255, 255);
    }
    public void ClearSlot()
    {
        _itemIcon.sprite = null;
        _itemIcon.color = new Color(255, 255, 255, 0);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke(this);
    }
}
