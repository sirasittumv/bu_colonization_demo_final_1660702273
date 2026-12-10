using UnityEngine;

[CreateAssetMenu(fileName = "FactionData", menuName = "Scriptable Objects/FactionData")]
public class FactionData : ScriptableObject
{
    public Nation nation;
    public string displayName;
    public bool isEuropean;
    public Sprite flagIcon;
    public Sprite shieldIcon;
    public Sprite unitIcon;
    public Sprite townIcon;
    public bool isTropicalNatives;
    public Sprite leaderSprite;

    [Header("Historical Leader & Traits")]
    public string leaderName;
    public string capitalName;
    [TextArea(2, 4)]
    public string flagDescription;
    [TextArea(3, 6)]
    public string leaderTraits;

    [Header("National Trait (Buff)")]
    public string nationalTraitName;
    [TextArea(2, 4)]
    public string nationalTraitDescription;

    [Header("Unique Unit")]
    public string uniqueUnitName;
    [TextArea(2, 4)]
    public string uniqueUnitDescription;
}
