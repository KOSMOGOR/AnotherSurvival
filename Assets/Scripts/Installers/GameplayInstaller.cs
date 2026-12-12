using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] Enemy.EnemySettings enemySettings;
    // [SerializeField] Enemy enemyPrefab;
    [SerializeField] XpItem xpItemPrefab;
    [SerializeField] Transform miniGamesRoot;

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

        Container.BindFactory<MiniGameInfo, IMiniGame, MiniGame.Factory>().FromMethod((container, miniGameInfo) => container.InstantiatePrefabForComponent<MiniGame>(miniGameInfo.miniGamePrefab, miniGamesRoot));
    }

    void InstallEnemies()
    {
        Container.BindInstance(enemySettings).AsSingle();
        Container.Bind<EnemyWaveConfig>().FromNewScriptableObjectResource("EnemyWaveConfig").AsSingle();
        Container.Bind<EnemyGoodZone>().AsSingle();
        Container.Bind<EnemyTargetGetter>().AsSingle();
    
        Container.Bind<IEnemy>().FromComponentInParents().WhenInjectedInto<EnemyPresenter>();

        Container.Bind<EnemySpawner>().FromComponentInHierarchy().AsSingle();
        Container.BindFactory<Enemy, float, Enemy, Enemy.Factory>().FromMethod((container, enemyPrefab, gameTime) => container.InstantiatePrefabForComponent<Enemy>(enemyPrefab, new object[] { gameTime }));

        Container.BindFactory<float, XpItem, XpItem.Factory>().FromComponentInNewPrefab(xpItemPrefab);
    }
}