using System;
using UnityEngine;
using Zenject;

public interface IMiniGame
{
    Vector2 Position { get; set; }
    Vector2 Size { get; }
    float MaxTime { get; }
    float TimePassed { get; }

    /// <summary>
    ///  On completed bool corresponds to successful completition
    /// </summary>
    event Action<bool> OnCompleted;

    void ShowAndStart();
    void Remove();

    public class Factory : PlaceholderFactory<MiniGameInfo, IMiniGame> {}
}
