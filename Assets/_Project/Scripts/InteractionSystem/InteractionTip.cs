using UnityEngine;

[RequireComponent(typeof(CanvasGroupControlller))]
public class InteractionTip : MonoBehaviour
{
    private CanvasGroupControlller _canvasGroupController;

    private void Start() => _canvasGroupController = GetComponent<CanvasGroupControlller>();

    public void Show()
    {
        _canvasGroupController.Enable(0.2f);
    }

    public void Hide()
    {
        _canvasGroupController.Disable(0.2f);
    }
}
