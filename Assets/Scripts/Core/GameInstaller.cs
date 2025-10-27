using Zenject;
using Core;
using UI;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private GameConfig config;
    [SerializeField] private TowerManager towerManager;
    [SerializeField] private UIManager uiManager;

    public override void InstallBindings()
    {
        Container.Bind<GameConfig>().FromInstance(config).AsSingle();
        Container.Bind<SaveManager>().AsSingle();
        Container.Bind<LocalizationManager>().AsSingle();
        Container.BindInstance(towerManager).AsSingle();
        Container.BindInstance(uiManager).AsSingle();
    }
}
