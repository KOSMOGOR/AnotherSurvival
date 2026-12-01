using System.Collections.Generic;
using UnityEngine;

public class ZoneAttackPatter : BaseAttackPattern
{
    [SerializeField] LayerMask layerMask;
    [SerializeReference, SubclassSelector] public List<EnemyEffect> effectsToApply = new();

    public override void AttackDirection(Vector2 position, Vector2 direction, ProjectileParams projectileParams)
    {
        foreach (Collider2D collider in Physics2D.OverlapCircleAll(position, projectileParams.area, layerMask))
        {
            Debug.Log(Vector2.Angle(direction, (Vector2)collider.transform.position - position) <= projectileParams.angle);
            if (!collider.TryGetComponent(out IEnemy enemy)) return;
            if (Vector2.Angle(direction, enemy.Position - position) <= projectileParams.angle) AffectEnemy(enemy, projectileParams);
        }
    }

    void AffectEnemy(IEnemy enemy, ProjectileParams projectileParams)
    {
        enemy.TakeDamage(projectileParams.damage);
        effectsToApply.ApplyEffects(enemy, projectileParams);
    }
}
