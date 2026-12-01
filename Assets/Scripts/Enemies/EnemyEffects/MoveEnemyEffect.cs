using System;
using UnityEngine;

[Serializable]
public class MoveEnemyEffect : EnemyEffect
{
    Vector2 direction = Vector2.zero;
    float speed;

    protected override string DurationParam => "";
    public override bool IsUnique => true;
    readonly string speedParam = "pull_speed";

    public override Vector2 EvaluateVelocity(Vector2 velocity) => velocity + direction * speed;

    public override EnemyEffect FromProjectileParams(ProjectileParams projectileParams)
    {
        MoveEnemyEffect enemyEffect = base.FromProjectileParams(projectileParams) as MoveEnemyEffect;
        enemyEffect.duration = 0.5f;
        enemyEffect.speed = projectileParams.EvaluateStat(speedParam);
        return enemyEffect;
    }

    public MoveEnemyEffect SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        return this;
    }
}
