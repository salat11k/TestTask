using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _closeSettings;

    [SerializeField] private CanvasGroupControlller _settingsPanel;

    private SceneLoadService _sceneLoadService;


    [Inject]
    private void Construct(SceneLoadService sceneLoadService) => _sceneLoadService = sceneLoadService;

    private void Start()
    {
        _playButton.onClick.AddListener(async () => { await _sceneLoadService.LoadScene(Scenes.GAME); });
        _settingsButton.onClick.AddListener(() => _settingsPanel.SwitchCanvasGroupState());
        _closeSettings.onClick.AddListener(() => _settingsPanel.SwitchCanvasGroupState());
    }
    private void OnDestroy()
    {
        _playButton.onClick.RemoveAllListeners();
        _closeSettings.onClick.RemoveAllListeners();
        _settingsButton.onClick.RemoveAllListeners();
    }
}
