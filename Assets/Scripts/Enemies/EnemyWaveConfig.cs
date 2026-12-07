using System;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyWaveConfig", menuName = "AnotherSurvival/Config/EnemyWaveConfig", order = -200)]
public class EnemyWaveConfig : ScriptableObject
{
    [SerializeField] Wave[] waves = {};

    public Wave GetCurrentWave(float time)
    {
        float timeChecked = 0f;
        foreach (Wave wave in waves)
        {
            timeChecked += wave.LastsSeconds;
            if (timeChecked >= time) return wave;
        }
        return waves[^1];
    }

    [Serializable]
    public class Wave
    {
        [field: SerializeField] public float LastsSeconds { get; private set; } = 60f;
        [field: SerializeField] public Enemy[] EnemyPrefabs { get; private set; } = {};
        [field: SerializeField] public float SpawnCooldown { get; private set; } = 1f;
        [field: SerializeField] public int SpawnCount { get; private set; } = 10;
    }
}
