using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class GameManager : MonoBehaviour
{
    [Inject] readonly InputManager _inputManager;
    [Inject] readonly GameConfig _gameConfig;
    [Inject] readonly PlayerFacade _playerFacade;
    [Inject] readonly EnemySpawner _enemySpawner;
    [Inject] readonly MiniGamesManager _miniGamesManager;
    [Inject] readonly UpgradeChoiceManager _upgradeChoiceManager;

    WeaponInfo[] weapons;
    Item[] items;
    IPlayerItemInfo[] playerItemInfos;

    void Start()
    {
        weapons = Resources.LoadAll<WeaponInfo>("Weapons");
        items = Resources.LoadAll<Item>("Items");
        playerItemInfos = (weapons as IPlayerItemInfo[]).Concat(items).ToArray();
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
        IMiniGame miniGame = _miniGamesManager.StartNewMiniGame();
        miniGame.OnCompleted += OnMiniGameCompleted;
    }

    void OnMiniGameCompleted(bool isSuccessful)
    {
        if (!isSuccessful) return;
        IEnumerable<IPlayerItemInfo> choices = GetRandomPlayerItemInfos(_gameConfig.choicesPerLevelUp);
        if (choices.Count() == 0) return;
        _upgradeChoiceManager.StartChoice(choices, true).Forget();
    }

    IEnumerable<IPlayerItemInfo> GetRandomPlayerItemInfos(int choiceCount) =>
        playerItemInfos.Where(pii => pii.CanBeGivenToPlayer(_playerFacade)).RandomSelectMultiple(choiceCount);
}
