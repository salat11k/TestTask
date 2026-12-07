using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class BootEntryPoint:IInitializable
{
    private readonly SceneLoadService _sceneLoader;

    public BootEntryPoint(SceneLoadService sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    public void Initialize()
    {
        StartGame().Forget();
    }

    private async UniTaskVoid StartGame()
    {
        await _sceneLoader.LoadScene(Scenes.MAIN_MENU);
    }
}
