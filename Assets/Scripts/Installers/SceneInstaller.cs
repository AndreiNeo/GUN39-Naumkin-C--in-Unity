using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private Battlefield battlefield;
    [SerializeField] private BattleController battleController;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private BattleSettings battleSettings;

    public override void InstallBindings()
    {
        
        Container.Bind<BattleSettings>().FromInstance(battleSettings).AsSingle();
        Container.Bind<Battlefield>().FromInstance(battlefield).AsSingle();
        Container.Bind<PlayerController>().FromInstance(playerController).AsSingle();
        Container.Bind<BattleController>().FromInstance(battleController).AsSingle();
        Container.Bind<GameState>().AsSingle();
        Container.Bind<MoveService>().AsSingle();
        Container.Bind<IGameplayCommand>().To<GameplayCommand>().AsSingle();
    }
}
