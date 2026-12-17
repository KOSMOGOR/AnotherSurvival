using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] Enemy.EnemySettings enemySettings;
    [SerializeField] XpItem xpItemPrefab;
    [SerializeField] Transform miniGamesRoot;
    [SerializeField] UpgradeChoice upgradeChoicePrefab;

    public override void InstallBindings()
    {
        InstallGame();
        InstallEnemies();
    }

    void InstallGame()
    {
        Container.Bind<GameManager>().FromComponentInHierarchy().AsSingle();
        Container.Bind<MiniGamesManager>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameCamera>().FromComponentInHierarchy().AsSingle();

        Container.Bind<GameConfig>().FromNewScriptableObjectResource("GameConfig").AsSingle();

        Container.BindFactory<MiniGameInfo, IMiniGame, IMiniGame.Factory>()
            .FromMethod((container, miniGameInfo) => container.InstantiatePrefabForComponent<MiniGame>(miniGameInfo.miniGamePrefab, miniGamesRoot));

        Container.Bind<UpgradeChoiceManager>().FromComponentInHierarchy().AsSingle();
        Container.BindFactory<IUpgradeChoice, IUpgradeChoice.Factory>().FromComponentInNewPrefab(upgradeChoicePrefab);
        Container.Bind<IUpgradeChoice>().FromComponentInParents().WhenInjectedInto<UpgradeChoicePresenter>();
    }

    void InstallEnemies()
    {
        Container.BindInstance(enemySettings).AsSingle();
        Container.Bind<EnemyWaveConfig>().FromNewScriptableObjectResource("EnemyWaveConfig").AsSingle();
        Container.Bind<EnemyGoodZone>().AsSingle();
        Container.Bind<EnemyTargetGetter>().AsSingle();
    
        Container.Bind<IEnemy>().FromComponentInParents().WhenInjectedInto<EnemyPresenter>();

        Container.Bind<EnemySpawner>().FromComponentInHierarchy().AsSingle();
        Container.BindFactory<Enemy, float, Enemy, Enemy.Factory>()
            .FromMethod((container, enemyPrefab, gameTime) => container.InstantiatePrefabForComponent<Enemy>(enemyPrefab, new object[] { gameTime }));

        Container.BindFactory<float, XpItem, XpItem.Factory>().FromComponentInNewPrefab(xpItemPrefab);
    }
}