using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] int maxEnemies = 10;
    [SerializeField] float enemySpawnIndent = 1f;

    readonly List<IEnemy> enemies = new();
    bool isRunning = false;
    public float TimePassed { get; private set; } = 0f;
    readonly Timer spawnCooldown = new();
    EnemyWaveConfig.Wave currentWave;

    [Inject] readonly Enemy.Factory _enemyFactory;
    [Inject] readonly GameCamera _gameCamera;
    [Inject] readonly EnemyWaveConfig _enemyWaveConfig;

    void Start()
    {
        UpdateCurrentWave();
    }

    void Update()
    {
        if (!isRunning) return;
        TimePassed += Time.deltaTime;
        spawnCooldown.Update(Time.deltaTime);
        if (enemies.Count < maxEnemies && spawnCooldown.IsCompleteAndReset())
        {
            SpawnEnemies(currentWave.SpawnCount);
            UpdateCurrentWave();
        }
    }

    void UpdateCurrentWave()
    {
        currentWave = _enemyWaveConfig.GetCurrentWave(TimePassed);
        spawnCooldown.SetMaxTime(currentWave.SpawnCooldown);
    }

    void SpawnEnemies(int count)
    {
        for (int i = 0; i < count; i++) SpawnEnemy(currentWave.EnemyPrefabs.RandomSelect());
    }

    void SpawnEnemy(Enemy enemyPrefab)
    {
        Enemy enemy = _enemyFactory.Create(enemyPrefab, TimePassed);
        enemy.transform.position = GetRandomEnemyPosition();

        enemy.OnDeath += OnEnemyDeath;
        enemies.Add(enemy);
    }

    void OnEnemyDeath(IDamageable enemy)
    {
        enemies.Remove(enemy as IEnemy);
    }

    Vector2 GetRandomEnemyPosition()
    {
        Rect cameraRectWorld = _gameCamera.CameraRectWorld;
        float indent = enemySpawnIndent;
        Vector2 indentVector = new(indent, indent);
        Rect[] spawnRects =
        {
            new(cameraRectWorld.position - indentVector, new(cameraRectWorld.width + indent * 2, indent)), // bottom
            new(cameraRectWorld.position.Add(x: -indent), new(indent, cameraRectWorld.height)), // left
            new(cameraRectWorld.position.Add(x: cameraRectWorld.width), new(indent, cameraRectWorld.height)), // right
            new(cameraRectWorld.position.Add(-indent, cameraRectWorld.height), new(cameraRectWorld.width + indent * 2, indent)) // top
        };
        Rect spawnRect = spawnRects.RandomSelectWeight(r => r.Area());
        Vector2 point = spawnRect.GetRandomPointInside();
        return point;
    }

    public void SetRunning(bool isRunning) => this.isRunning = isRunning;
}
