using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] private InteractionTip _interactionTip;

    public override void InstallBindings()
    {
        Container.Bind<IInput>().To<PlayerInput>().AsSingle().NonLazy();
        Container.Bind<InteractionTip>().FromInstance(_interactionTip).AsSingle().NonLazy();
    }
}