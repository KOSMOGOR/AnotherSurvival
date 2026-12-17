using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class UpgradeChoiceManager : MonoBehaviour
{
    [Inject] readonly IUpgradeChoice.Factory _upgradeChoiceFactory;
    [Inject] readonly PlayerFacade _playerFacade;

    readonly List<IUpgradeChoice> upgradeChoices = new();
    bool choiceInProcess = false;
    IPlayerItemInfo selectedItemInfo = null;

    public async UniTask StartChoice(IEnumerable<IPlayerItemInfo> choices, bool pauseGame)
    {
        if (choiceInProcess) return;
        choiceInProcess = true;
        if (pauseGame) Time.timeScale = 0f;

        await DoChoice(choices);

        if (pauseGame) Time.timeScale = 1f;
        choiceInProcess = false;
    }

    async UniTask DoChoice(IEnumerable<IPlayerItemInfo> choices)
    {
        int itemInfoCount = choices.Count();
        if (itemInfoCount == 0) return;

        EnsureChoicesExists(itemInfoCount);
        for (int i = 0; i < upgradeChoices.Count; i++)
        {
            IUpgradeChoice upgradeChoice = upgradeChoices[i];
            if (i < itemInfoCount)
            {
                upgradeChoice.SetActive(true);
                upgradeChoice.SetChoice(choices.ElementAt(i));
            }
            else upgradeChoice.SetActive(false);
        }

        selectedItemInfo = null;
        await UniTask.WaitUntil(() => selectedItemInfo != null);
        selectedItemInfo.GiveToPlayer(_playerFacade);
        foreach (IUpgradeChoice upgradeChoice in upgradeChoices) upgradeChoice.SetActive(false);
    }

    void EnsureChoicesExists(int choiceCount)
    {
        while (upgradeChoices.Count < choiceCount)
        {
            int i = upgradeChoices.Count;
            IUpgradeChoice upgradeChoice = _upgradeChoiceFactory.Create();
            if (upgradeChoice is MonoBehaviour mb) mb.transform.SetParent(transform, false);
            upgradeChoice.SetActive(false);
            upgradeChoice.OnSelected += OnSelectUpgradeChoice;
            upgradeChoices.Add(upgradeChoice);
        }
    }

    void OnSelectUpgradeChoice(IPlayerItemInfo playerItemInfo)
    {
        if (selectedItemInfo != null) return;
        selectedItemInfo = playerItemInfo;
    }
}
