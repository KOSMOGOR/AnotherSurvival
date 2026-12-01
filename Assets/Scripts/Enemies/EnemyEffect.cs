using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class EnemyEffect
{
    protected float duration;

    protected abstract string DurationParam { get; }
    public virtual bool IsUnique => false;

    public void Update(float deltaTime)
    {
        duration -= deltaTime;
        if (duration < 0f) duration = 0f;
    }

    public bool IsExpired() => duration <= 0f;


    public virtual float EvaluateSpeed(float speed) => speed;

    public virtual Vector2 EvaluateVelocity(Vector2 velocity) => velocity;

    public void ApplyEffect(IEnemy enemy, ProjectileParams projectileParams) => enemy.AddEffect(FromProjectileParams(projectileParams));

    public virtual EnemyEffect FromProjectileParams(ProjectileParams projectileParams)
    {
        EnemyEffect enemyEffect = (EnemyEffect)MemberwiseClone();
        duration = projectileParams.EvaluateStat(DurationParam);
        return enemyEffect;
    }
}

public static class EnemyEffectExtensions
{
    public static void ApplyEffects(this IEnumerable<EnemyEffect> effects, IEnemy enemy, ProjectileParams projectileParams)
    {
        foreach (var effect in effects) effect.ApplyEffect(enemy, projectileParams);
    }
}
