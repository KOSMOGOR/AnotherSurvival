using System;

[Serializable]
public class SlowEnemyEffect : EnemyEffect
{
    float slowCoefficient = 0f;

    protected override string DurationParam => "slow_duration";
    public override bool IsUnique => true;
    readonly string slowPercentParam = "slow_percent";

    public override float EvaluateSpeed(float speed) => speed * (1f - slowCoefficient);

    public override EnemyEffect FromProjectileParams(ProjectileParams projectileParams)
    {
        SlowEnemyEffect enemyEffect = base.FromProjectileParams(projectileParams) as SlowEnemyEffect;
        enemyEffect.slowCoefficient = projectileParams.EvaluateStat(slowPercentParam) / 100f;
        return enemyEffect;
    }
}
