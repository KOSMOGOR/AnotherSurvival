using UnityEngine;
using Zenject;

[RequireComponent(typeof(Rigidbody2D))]
public class XpItem : GroudItem
{
    [field: SerializeField] public float BaseXp { get; private set; } = 10f;
    [field: SerializeField] public float XpPerMinute { get; private set; } = 1f;

    [Inject] readonly float _gameTime;

    protected override void OnPlayerContact(Player player) => player.AddXp(EvaluateXp());

    float EvaluateXp() => BaseXp + _gameTime * XpPerMinute / 60f;

    public class Factory : PlaceholderFactory<float, XpItem> {}
}
