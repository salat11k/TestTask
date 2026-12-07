using UnityEngine;
using Zenject;

public class BootInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<BootEntryPoint>().AsSingle().NonLazy();
    }
}