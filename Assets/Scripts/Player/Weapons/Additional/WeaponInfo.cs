using UnityEngine;

[CreateAssetMenu(fileName = "WeaponInfo", menuName = "AnotherSurvival/Weapons/WeaponInfo", order = -200)]
public class WeaponInfo : ScriptableObject, IPlayerItemInfo
{
    public BaseWeapon weaponPrefab;
    public WeaponConfig weaponConfig;

    public string ItemName => weaponConfig.Name;
    public Sprite ItemSprite => weaponConfig.Icon;

    public bool CanBeGivenToPlayer(PlayerFacade playerFacade) =>
        playerFacade.GetWeaponLevel(this) < weaponConfig.MaxLevel && playerFacade.GetWeaponCount() < playerFacade.GameConfig.maxWeaponCount;

    public void GiveToPlayer(PlayerFacade playerFacade) => playerFacade.AddOrUpgradeWeapon(this);
}
