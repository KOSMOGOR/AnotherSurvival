using System.Collections.Generic;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(RectTransform))]
public class MiniGamesManager : MonoBehaviour
{
    readonly List<IMiniGame> miniGames = new();

    [Inject] readonly IMiniGame.Factory _miniGameFactory;
    RectTransform rectTransform;

    MiniGameInfo[] possibleMiniGames;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        possibleMiniGames = Resources.LoadAll<MiniGameInfo>("MiniGames");
    }

    public IMiniGame StartNewMiniGame() => StartNewMiniGame(possibleMiniGames.RandomSelect());

    public IMiniGame StartNewMiniGame(MiniGameInfo miniGameInfo)
    {
        IMiniGame miniGame = _miniGameFactory.Create(miniGameInfo);
        miniGame.Position = GetRandomMiniGamePosition(miniGame.Size);
        if (miniGame is MiniGame mg) mg.transform.SetParent(transform, false);
        miniGames.Add(miniGame);
        miniGame.OnCompleted += isSuccessful => Debug.Log($"{(isSuccessful ? "Mini game completed" : "Mini game failed")}");
        miniGame.ShowAndStart();
        return miniGame;
    }

    Vector2 GetRandomMiniGamePosition(Vector2 size)
    {
        return rectTransform.rect.Add(size: -size).GetRandomPointInsideLocal();
    }
}
