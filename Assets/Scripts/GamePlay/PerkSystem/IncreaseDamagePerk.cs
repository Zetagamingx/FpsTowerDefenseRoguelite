using UnityEngine;

[CreateAssetMenu(menuName = "Game/Perks/Increase Damage")]
public class IncreaseDamagePerk : PerkData
{
    [SerializeField] private int damageBonus;

    public override void ApplyPerk()
    {
        PlayerStats.Instance.bonusDamage += damageBonus;

        Debug.Log($"Damage increased by {damageBonus}");
    }
}