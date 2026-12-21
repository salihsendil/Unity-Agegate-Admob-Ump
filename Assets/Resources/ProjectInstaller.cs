using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    [SerializeField] private AgeGatePanelController ageGatePanelPrefab;

    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<SaveService>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<AgeGateService>().AsSingle().WithArguments(ageGatePanelPrefab).NonLazy();
        Container.Bind<ConsentService>().AsSingle().NonLazy();
        Container.Bind<AdsService>().AsSingle().NonLazy();
    }
}