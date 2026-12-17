using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UpgradeChoice : MonoBehaviour, IUpgradeChoice, IPointerClickHandler
{
    IPlayerItemInfo _playerItemInfo;

    public event Action<IPlayerItemInfo> OnSelected;
    public event Action<IPlayerItemInfo> OnInfoSet;

    public bool IsActive => gameObject.activeSelf;

    public void SetChoice(IPlayerItemInfo playerItemInfo)
    {
        _playerItemInfo = playerItemInfo;
        OnInfoSet?.Invoke(_playerItemInfo);
    }

    public void SetActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsActive) return;
        OnSelected?.Invoke(_playerItemInfo);
    }
}
