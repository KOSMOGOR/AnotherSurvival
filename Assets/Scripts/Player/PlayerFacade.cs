using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class PlayerFacade : MonoBehaviour
{
    [Inject] public Player Player { get; private set; }
    [Inject] public PlayerMovement PlayerMovement { get; private set; }
    [Inject] public PlayerWeapons PlayerWeapons { get; private set; }
    [Inject] public GameConfig GameConfig { get; private set; }

    public void ProvideInput(PlayerInputInfo inputInfo) => PlayerMovement.ProvideInput(inputInfo);

    public Vector2 Position => Player.Position;
    public Vector2 Forward => PlayerMovement.Forward;

    public float CurrentHp => Player.Hp;
    public float MaxHp => Player.MaxHp;
    public int CurrentLevel => Player.CurrentLevel;
    public float CurrentXp => Player.CurrentXp;
    public float XpForCurrentLevel => Player.XpForCurrentLevel;

    public int GetWeaponLevel(WeaponInfo weaponInfo) => PlayerWeapons.GetWeapon(weaponInfo)?.level ?? 0;

    public void AddOrUpgradeWeapon(WeaponInfo weaponInfo)
    {
        if (!PlayerWeapons.HasWeapon(weaponInfo)) PlayerWeapons.AddWeapon(weaponInfo);
        else PlayerWeapons.UpgradeWeapon(weaponInfo);
    }

    public int GetWeaponCount() => PlayerWeapons.WeaponRuntimeInfos.Count();

    public int GetItemLevel(Item item) => PlayerWeapons.GetItem(item)?.level ?? 0;

    public void AddOrUpgradeItem(Item item)
    {
        if (!PlayerWeapons.HasItem(item)) PlayerWeapons.AddItem(item);
        else PlayerWeapons.UpgradeItem(item);
    }

    public int GetItemCount() => PlayerWeapons.ItemRuntimeInfos.Count();

    public float EvaluateDamage(BaseWeapon weapon) => PlayerWeapons.EvaluateFullStat(weapon.WeaponConfig, wc => wc.DamageBase, (lc, stat) => stat + lc.DamageDelta, (pls, stat) => stat * (1 + pls.damage));
    public float EvaluateReload(BaseWeapon weapon) => PlayerWeapons.EvaluateFullStat(weapon.WeaponConfig, wc => wc.ReloadBase, (lc, stat) => stat + lc.ReloadDelta, (pls, stat) => stat * (1 + pls.reload));
    public float EvaluateArea(BaseWeapon weapon) => PlayerWeapons.EvaluateFullStat(weapon.WeaponConfig, wc => wc.AreaBase, (lc, stat) => stat + lc.AreaDelta, (pls, stat) => stat * (1 + pls.area));
    public float EvaluateAngle(BaseWeapon weapon) => PlayerWeapons.EvaluateFullStat(weapon.WeaponConfig, wc => wc.AngleBase, (lc, stat) => stat + lc.AngleDelta, (pls, stat) => stat * (1 + pls.angle));
    public float EvaluateAdditionalStat(BaseWeapon weapon, string statName) => PlayerWeapons.EvaluateFullStat(weapon.WeaponConfig, wc => wc.AdditionalStats.GetValueOrDefault(statName, 0f), (lc, stat) => stat + lc.AdditionalStats.GetValueOrDefault(statName, 0f), null);
}
