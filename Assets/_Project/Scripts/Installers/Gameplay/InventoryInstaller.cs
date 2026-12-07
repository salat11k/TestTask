using UnityEngine;
using Zenject;

public class InventoryInstaller : MonoInstaller
{
    [SerializeField] private InventoryView _inventoryView;
    [SerializeField] private InventoryData _inventoryData;

    public override void InstallBindings()
    {
        Container.Bind<InventoryData>().FromInstance(_inventoryData).AsSingle();
        Container.Bind<InventoryView>().FromInstance(_inventoryView).AsSingle();

        Container.BindInterfacesAndSelfTo<InventoryPresenter>().AsSingle().NonLazy();
    }
}