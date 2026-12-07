using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] private InteractionTip _interactionTip;
    [SerializeField] private CinemachineInputAxisController _cinemachineInputAxisController;

    public override void InstallBindings()
    {
        Container.Bind<CinemachineInputAxisController>().FromInstance(_cinemachineInputAxisController).AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PlayerInput>().AsSingle().NonLazy();
        Container.Bind<InteractionTip>().FromInstance(_interactionTip).AsSingle();
    }
}