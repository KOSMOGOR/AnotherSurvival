using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class GroudItem : MonoBehaviour
{
    [field: SerializeField] public bool ShouldBePulled { get; private set; } = false;
    [field: SerializeField] public float PullSpeed { get; private set; } = 5f;
    [field: SerializeField] public float PullAcceleration { get; private set; } = 2f;

    protected Rigidbody2D _rb;

    protected Transform _pullsTo;
    protected float currentSpeed = 0f;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!_pullsTo)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        if (currentSpeed < PullSpeed) currentSpeed += Mathf.Min(PullAcceleration * Time.fixedDeltaTime, PullSpeed);
        _rb.linearVelocity = ToPullsTo.WithLength(currentSpeed);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.TryGetComponent(out Player player))
        {
            OnPlayerContact(player);
            Destroy(gameObject);
        }
    }

    protected abstract void OnPlayerContact(Player player);

    public void SetPullsTo(Transform pullsTo, bool force = false)
    {
        if (!ShouldBePulled && !force) return;
        if (_pullsTo == pullsTo) return;
        _pullsTo = pullsTo;
        if (_pullsTo) currentSpeed = -PullSpeed / 2f;
    }

    public Vector2 ToPullsTo => _pullsTo.position - transform.position;
}
