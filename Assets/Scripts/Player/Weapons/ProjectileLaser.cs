using UnityEngine;

public class ProjectileLaser : BaseProjectile
{
    [SerializeField] Timer damageCooldownTime = new(0.5f);
    [SerializeField] float laserDistance = 10f;
    [SerializeField] MoveEnemyEffect moveEnemyEffect;

    static readonly float[] laserAngles = new float[] { 0f, 180, 90f, -90f };

    int laserCount;

    protected override void Start()
    {
        base.Start();
        laserCount = (int)_projectileParams.EvaluateStat(AdditionalStats.LASER_COUNT);
        laserCount = Mathf.Clamp(laserCount, 1, laserAngles.Length);
    }

    protected override void FixedUpdate()
    {
        _rb.linearVelocity = Vector2.zero;
        damageCooldownTime.Update(Time.fixedDeltaTime);
        if (damageCooldownTime.IsCompleteAndReset())
        {
            for (int i = 0; i < laserCount; i++) CastLaserInDirection(Direction.RotatedBy(laserAngles[i]));
        }
    }

    void CastLaserInDirection(Vector2 direction)
    {
        float pullRadius = EvaluatePullRadius();
        foreach (RaycastHit2D raycastHit in Physics2D.CircleCastAll(Position, _projectileParams.area / 2f + pullRadius, direction, laserDistance))
        {
            Vector2 localEnemyPosition = raycastHit.point - Position;
            if (IsPointInLaser(localEnemyPosition, Direction, pullRadius) && raycastHit.collider.TryGetComponent(out IEnemy enemy))
            {
                moveEnemyEffect.ApplyEffect(enemy, _projectileParams);
                if (IsPointInLaser(localEnemyPosition, Direction))
                {
                    AffectEnemy(enemy);
                    Direction.ProjectionFrom(localEnemyPosition, out Vector2 _, out Vector2 perpendicular);
                    enemy.AddEffect(
                        (moveEnemyEffect.FromProjectileParams(_projectileParams) as MoveEnemyEffect).SetDirection(perpendicular)
                    );
                }
            }
        }
    }

    bool IsPointInLaser(Vector2 point, Vector2 direction, float additionalArea = 0f)
    {
        direction.ProjectionLenFrom(point, out float projectionLen, out float perpendicularLen);
        if (projectionLen < 0f) return false;
        float maxPossibleDistance = Mathf.Min(projectionLen * EvaluateGrowthSpeed(), _projectileParams.area / 2f) + additionalArea;
        return perpendicularLen <= maxPossibleDistance;
    }

    float EvaluateGrowthSpeed() => _projectileParams.EvaluateStat("growth_speed");
    float EvaluatePullRadius() => _projectileParams.EvaluateStat("pull_radius");
}
