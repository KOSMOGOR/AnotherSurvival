using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour, IEnemy
{
    [SerializeField] float canBeOutOfZone = 5f;

    EnemySettings _settings;
    [Inject] readonly EnemyGoodZone _enemyGoodZone;
    [Inject] readonly EnemyTargetGetter _enemyTargetGetter;
    [Inject] readonly XpItem.Factory _xpItemFactory;
    [Inject] readonly float _gameTime;
    Rigidbody2D _rb;

    float outOfZone = 0f;

    public event Action<IDamageable, float> OnTakeDamage;
    public event Action<IDamageable> OnDeath;

    public Vector2 Position => this != null ? transform.position : Vector2.zero;
    [field: SerializeField] public float MaxHp { get; private set; } = 20f;
    [field: SerializeField] public float Hp { get; private set; }
    public bool IsTooLongOutOfZone => outOfZone >= canBeOutOfZone;
    List<EnemyEffect> enemyEffects = new();

    [Inject]
    public void Contstruct(EnemySettings settings)
    {
        _settings = settings;
    }

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        Hp = MaxHp;
    }

    void FixedUpdate()
    {
        UpdateEffects(Time.fixedDeltaTime);
        CheckEnemyInZone(Time.fixedDeltaTime);
        Move(Time.fixedDeltaTime);
    }

    void CheckEnemyInZone(float deltaTime)
    {
        if (!_enemyGoodZone.IsInZone(transform.position)) outOfZone += deltaTime;
        else outOfZone = 0f;
    }

    void Move(float deltaTime)
    {
        Vector2 toTarget = _enemyTargetGetter.GetTarget() - (Vector2)transform.position;
        float maxSpeedDt = EvaluateSpeed(_settings.speed) * deltaTime;
        Vector2 velocity = (toTarget.magnitude > maxSpeedDt ? toTarget.WithLength(maxSpeedDt) : toTarget) / deltaTime;
        _rb.linearVelocity = EvaluateVelocity(velocity);
    }

    public void TakeDamage(float damage)
    {
        Hp -= damage;
        OnTakeDamage?.Invoke(this, damage);
        if (Hp <= 0) Die();
    }

    public void AddEffect(EnemyEffect enemyEffect) => enemyEffects.Add(enemyEffect);

    public void Die()
    {
        XpItem xpItem = _xpItemFactory.Create(_gameTime);
        xpItem.transform.position = transform.position;
        OnDeath?.Invoke(this);
        Remove();
    }

    public void Remove()
    {
        Destroy(gameObject);
    }

    void UpdateEffects(float deltaTime)
    {
        foreach (EnemyEffect enemyEffect in enemyEffects)
            enemyEffect.Update(deltaTime);
        enemyEffects = enemyEffects.Where(ee => !ee.IsExpired()).ToList();
    }

    float EvaluateSpeed(float baseSpeed) => enemyEffects.Aggregate(baseSpeed, (speed, effect) => effect.EvaluateSpeed(speed));
    Vector2 EvaluateVelocity(Vector2 baseVelocity) => enemyEffects.Aggregate(baseVelocity, (velocity, effect) => effect.EvaluateVelocity(velocity));

    [Serializable]
    public class EnemySettings
    {
        public float speed = 1f;
    }

    public class Factory : PlaceholderFactory<Enemy, float, Enemy> {}
}
