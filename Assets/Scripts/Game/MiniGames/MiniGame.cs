using System;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(RectTransform))]
public abstract class MiniGame : MonoBehaviour, IMiniGame
{
    [SerializeField] GameObject miniGameRenderer;
    [field: SerializeField] public float MaxTime { get; private set; } = 60f;

    bool isActive = false;
    public float TimePassed { get; private set; } = 0f;

    public RectTransform RectTransform { get; private set; }

    public virtual bool IsSuccessful => false;
    public virtual bool IsFailed => TimePassed >= MaxTime;
    public virtual Vector2 Size => new(RectTransform.rect.width, RectTransform.rect.height);
    public Vector2 Position
    {
        get { return RectTransform.position; }
        set { RectTransform.position = value; }
    }

    public event Action<bool> OnCompleted;

    void Awake()
    {
        SetShown(false);
        RectTransform = GetComponent<RectTransform>();
    }

    protected virtual void Update()
    {
        if (isActive)
        {
            TimePassed += Time.deltaTime;
            OnMiniGameUpdate();
            CheckIfCompleted();
        }
    }

    void CheckIfCompleted()
    {
        if (IsSuccessful) SetCompleted(true);
        else if (IsFailed) SetCompleted(false);
    }

    public void SetCompleted(bool isSuccessful)
    {
        OnCompleted?.Invoke(isSuccessful);
        Remove();
    }

    public void ShowAndStart()
    {
        SetShown(true);
        isActive = true;
    }

    void SetShown(bool isShown)
    {
        miniGameRenderer.SetActive(isShown);
    }

    public void Remove() => Destroy(gameObject);

    protected virtual void OnMiniGameUpdate() {}

    public class Factory : PlaceholderFactory<MiniGameInfo, IMiniGame> {}
}
