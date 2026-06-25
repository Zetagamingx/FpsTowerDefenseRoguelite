using UnityEngine;

public abstract class PerkData : ScriptableObject
{
    public string perkName;

    [TextArea]
    public string perkDescription;

    public Sprite perkIcon;

    public abstract void ApplyPerk();
}
