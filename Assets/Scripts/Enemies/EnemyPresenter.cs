using DG.Tweening;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyPresenter : MonoBehaviour
{
    [SerializeField] Color onDamageColor = Color.white;
    [SerializeField] float changeTime = 0.5f;

    Color originalColor;
    Tween colorChangeTween;

    [Inject] readonly IEnemy _enemy;

    SpriteRenderer _spriteRenderer;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = _spriteRenderer.color;
    }

    void Start()
    {
        _enemy.OnTakeDamage += OnTakeDamage;
    }

    void OnTakeDamage(IDamageable damageable, float damage)
    {
        if (colorChangeTween != null && colorChangeTween.active) colorChangeTween.Kill();
        _spriteRenderer.color = onDamageColor;
        colorChangeTween = _spriteRenderer.DOColor(originalColor, changeTime).SetLink(gameObject);
    }
}
