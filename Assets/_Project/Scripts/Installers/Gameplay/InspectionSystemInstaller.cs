using UnityEngine;
using Zenject;

public class InspectionSystemInstaller : MonoInstaller
{
    [SerializeField] private InspectionSystemView _view;
    [SerializeField] private InspectionSystemData _config;

    public override void InstallBindings()
    {
        Container.Bind<InspectionSystemView>().FromInstance(_view).AsSingle().NonLazy();
        Container.Bind<InspectionSystemData>().FromInstance(_config).AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<InspectionSystemPresenter>().AsSingle().NonLazy();
    }
}