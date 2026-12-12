using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Inject] readonly InputManager _inputManager;
    [Inject] readonly PlayerFacade _playerFacade;
    [Inject] readonly EnemySpawner _enemySpawner;
    [Inject] readonly MiniGamesManager _miniGamesManager;

    void Start()
    {
        _playerFacade.Player.OnNewLevel += OnNewLevel;
        _enemySpawner.SetRunning(true);
    }

    void OnDestroy()
    {
        _playerFacade.Player.OnNewLevel -= OnNewLevel;
    }

    void Update()
    {
        _playerFacade.ProvideInput(_inputManager.InputInfo);
    }

    void OnNewLevel()
    {
        _miniGamesManager.StartNewMiniGame();
    }
}
