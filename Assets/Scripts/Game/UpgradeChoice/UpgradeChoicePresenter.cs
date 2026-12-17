using TMPro;
using UnityEngine;
using Zenject;

public class UpgradeChoicePresenter : MonoBehaviour
{
    [SerializeField] TMP_Text upgradeChoiceNameText;

    [Inject] readonly IUpgradeChoice _upgradeChoice;

    void Awake()
    {
        _upgradeChoice.OnInfoSet += OnInfoSet;
    }

    void OnInfoSet(IPlayerItemInfo playerItemInfo)
    {
        upgradeChoiceNameText.text = playerItemInfo.ItemName;
    }
}
