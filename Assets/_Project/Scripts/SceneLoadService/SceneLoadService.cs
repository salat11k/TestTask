using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

public class SceneLoadService
{
    private readonly ZenjectSceneLoader _sceneLoader;
    private readonly LoadingScreenView _loadingScreen;

    private bool _isLoading;

    public SceneLoadService(ZenjectSceneLoader sceneLoader, LoadingScreenView loadingScreen)
    {
        _sceneLoader = sceneLoader;
        _loadingScreen = loadingScreen;
    }

    public async UniTask LoadScene(string sceneName, LoadSceneMode loadMode = LoadSceneMode.Single)
    {
        if (_isLoading)
            return;

        _isLoading = true;

        _loadingScreen.Enable();
        _loadingScreen.SetProgress(0);

        await UniTask.Yield();

        var operation = _sceneLoader.LoadSceneAsync(sceneName,loadMode);

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            _loadingScreen.SetProgress(
                operation.progress / 0.9f
            );

            await UniTask.Yield();
        }

        _loadingScreen.SetProgress(1f);

        operation.allowSceneActivation = true;

        await operation.ToUniTask();

        _loadingScreen.Disable();

        _isLoading = false;
    }
}
