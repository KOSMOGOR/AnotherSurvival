using System;
using Zenject;

public interface IUpgradeChoice
{
    event Action<IPlayerItemInfo> OnSelected;
    event Action<IPlayerItemInfo> OnInfoSet;

    void SetChoice(IPlayerItemInfo playerItemInfo);

    void SetActive(bool isActive);
    bool IsActive { get; }

    public class Factory : PlaceholderFactory<IUpgradeChoice> {}
}
