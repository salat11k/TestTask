using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Audio;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    [SerializeField] private LoadingScreenView _loadingScreen;
    [SerializeField] private AudioMixer _audioMixer;

    public override void InstallBindings()
    {

        Container.Bind<EventBus>().FromNew().AsSingle().NonLazy();

        Container.Bind<AudioMixer>().FromInstance(_audioMixer).AsSingle().NonLazy();

        Container.Bind<GameAudioController>().FromNew().AsSingle().NonLazy();

        Container.Bind<LoadingScreenView>()
            .FromComponentInNewPrefab(_loadingScreen)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<SceneLoadService>()
           .AsSingle().NonLazy();
    }
}