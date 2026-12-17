using UnityEngine;

public interface IPlayerItemInfo
{
    string ItemName { get; }
    Sprite ItemSprite { get; }

    bool CanBeGivenToPlayer(PlayerFacade playerFacade);
    void GiveToPlayer(PlayerFacade playerFacade);
}
