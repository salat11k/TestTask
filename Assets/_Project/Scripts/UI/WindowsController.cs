using AYellowpaper.SerializedCollections;
using UnityEngine;
using Zenject;

public class WindowsController : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<GameplayWindows, CanvasGroupControlller> _windows;

    private IInput _input;

    [Inject]
    private void Construct(IInput input) => _input = input;
    private void Start()
    {
        if (_windows == null || _windows.Count == 0)
        {
            Debug.LogError("[ERR] -- Windows dictionary is empty!");
            enabled = false;
            return;
        }

        if (_input == null)
        {
            Debug.LogError("[ERR] -- IInput is not injected!");
            enabled = false;
            return;
        }

        _input.OnInventoryWindow += SwitchInventoryWindowState;
        _input.OnPause += SwitchPauseWindowState;
    }
    private void OnDestroy()
    {
        if (_input == null) return;

        _input.OnInventoryWindow -= SwitchInventoryWindowState;
        _input.OnPause -= SwitchPauseWindowState;
    }


    private void SwitchInventoryWindowState()
    {
        if (!TryGetWindow(GameplayWindows.Pause, out var pauseWindow)) return;
        if (!TryGetWindow(GameplayWindows.Inventory, out var inventoryWindow)) return;

        if (pauseWindow.Enabled) return;

        ToggleWindow(inventoryWindow);
    }

    private void SwitchPauseWindowState()
    {
        if (!TryGetWindow(GameplayWindows.Pause, out var pauseWindow)) return;
        if (!TryGetWindow(GameplayWindows.Inventory, out var inventoryWindow)) return;

        if (inventoryWindow.Enabled)
            inventoryWindow.Disable();

        ToggleWindow(pauseWindow);
    }
    private void ToggleWindow(CanvasGroupControlller window)
    {
        window.SwitchCanvasGroupState();

        if (window.Enabled)
            _input.DisablePlayerInput();
        else
            _input.EnablePlayerInput();
    }

    private bool TryGetWindow(GameplayWindows key, out CanvasGroupControlller window)
    {
        if (_windows != null && _windows.TryGetValue(key, out window) && window != null)
            return true;

        Debug.LogError($"[ERR] -- Window '{key}' is not assigned!");
        window = null;
        return false;
    }
}

public enum GameplayWindows
{
    Pause,
    Inventory
}
