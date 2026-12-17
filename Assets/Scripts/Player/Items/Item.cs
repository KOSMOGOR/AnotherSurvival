using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "AnotherSurvival/Item", order = -200)]
public class Item : ScriptableObject, IPlayerItemInfo
{
    [field: SerializeField] public string ItemName { get; private set; }
    [field: SerializeField] public Sprite ItemSprite { get; private set; }
    [field: SerializeField] public string Description { get; private set; }
    [field: SerializeField] public PerLevelStats BaseStats { get; private set; }
    [field: SerializeField] public PerLevelStats DeltaStats { get; private set; }

    public bool CanBeGivenToPlayer(PlayerFacade playerFacade) =>
        playerFacade.GetItemLevel(this) < playerFacade.GameConfig.maxItemLevel && playerFacade.GetItemCount() < playerFacade.GameConfig.maxItemCount;

    public void GiveToPlayer(PlayerFacade playerFacade) => playerFacade.AddOrUpgradeItem(this);

    [Serializable]
    public struct PerLevelStats
    {
        public float maxHealth;
        public float healthRegen;
        public float damage;
        public float reload;
        public float area;
        public float angle;
        public float xp;
    }
}
