using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "AnotherSurvival/Config/GameConfig", order = -200)]
public class GameConfig : ScriptableObject
{
    public int maxWeaponCount = 3;
    public int maxItemCount = 3;
    public int maxItemLevel = 5;
    public int choicesPerLevelUp = 3;
}
