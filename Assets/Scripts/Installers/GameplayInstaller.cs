using UnityEngine;
using Zenject;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] Enemy.EnemySettings enemySettings;
    [SerializeField] Enemy enemyPrefab;
    [SerializeField] XpItem xpItemPrefab;

    public override void InstallBindings()
    {
        InstallGame();
        InstallEnemies();
    }

    void InstallGame()
    {
        Container.Bind<GameManager>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameCamera>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameConfig>().FromNewScriptableObjectResource("GameConfig").AsSingle();
    }

    void InstallEnemies()
    {
        Container.BindInstance(enemySettings).AsSingle();
        Container.Bind<EnemyGoodZone>().AsSingle();
        Container.Bind<EnemyTargetGetter>().AsSingle();
    
        Container.Bind<IEnemy>().FromComponentInParents().WhenInjectedInto<EnemyPresenter>();

        Container.Bind<EnemySpawner>().FromComponentInHierarchy().AsSingle();
        Container.BindFactory<Enemy, Enemy.Factory>().FromComponentInNewPrefab(enemyPrefab);

        Container.BindFactory<XpItem, XpItem.Factory>().FromComponentInNewPrefab(xpItemPrefab);
    }
}