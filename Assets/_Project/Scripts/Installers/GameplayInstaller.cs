using NaughtyAttributes;
using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] private InteractionTip _interactionTip;

    [Header("Inventory Components")]
    [SerializeField] private InventoryView _inventoryView;
    [SerializeField] private InventoryData _inventoryData;

    public override void InstallBindings()
    {
        Container.Bind<IInput>().To<PlayerInput>().AsSingle().NonLazy();
        Container.Bind<InteractionTip>().FromInstance(_interactionTip).AsSingle();

        Container.Bind<InventoryData>().FromInstance(_inventoryData).AsSingle();
        Container.Bind<InventoryView>().FromInstance(_inventoryView).AsSingle();

        Container.BindInterfacesAndSelfTo<InventoryPresenter>().AsSingle().NonLazy();
    }
}