using UnityEngine;
using System.Collections.Generic;

public enum Nation
{
    England,
    France,
    Spain,
    Netherland,
    Portugal,
    Sioux,
    Tupi,
    Iroquois,
    Apache,
    Aztec,
    Huron,
    Maya,
    Inca
}

public class Faction : MonoBehaviour
{
    [SerializeField]
    private Nation nation;
    public Nation Nation { get { return nation; } }

    [SerializeField]
    private bool isEuropean;
    public bool IsEuropean { get { return isEuropean; } }

    [SerializeField]
    private Transform townParent;
    public Transform TownParent { get { return townParent; } }

    [SerializeField]
    private Transform unitParent;
    public Transform UnitParent { get { return unitParent; } }

    [SerializeField]
    private Sprite flagIcon;
    public Sprite FlagIcon { get { return flagIcon; } }

    [SerializeField]
    private Sprite shieldIcon;
    public Sprite ShieldIcon { get { return shieldIcon; } }

    [SerializeField]
    private Sprite unitIcon;
    public Sprite UnitIcon { get { return unitIcon; } }

    [SerializeField]
    private Sprite townIcon;
    public Sprite TownIcon { get { return townIcon; } }

    [SerializeField]
    private List<Town> towns = new List<Town>();
    public List<Town> Towns { get { return towns; } set { towns = value; } }

    [SerializeField]
    private List<Unit> units = new List<Unit>();
    public List<Unit> Units { get { return units; } set { units = value; } }

    [SerializeField]
    private bool isTropicalNatives;
    public bool IsTropicalNatives { get { return isTropicalNatives; } }

    [SerializeField]
    private int money = 1000;
    public int Money { get { return money; } set { money = value; } }

    [SerializeField]
    private Sprite leaderSprite;
    public Sprite LeaderSprite { get { return leaderSprite; } }

    [SerializeField]
    private string displayName;
    public string DisplayName { get { return string.IsNullOrEmpty(displayName) ? nation.ToString() : displayName; } }

    [SerializeField]
    private string leaderName;
    public string LeaderName { get { return leaderName; } }

    [SerializeField]
    private string capitalName;
    public string CapitalName { get { return capitalName; } }

    [SerializeField]
    private string flagDescription;
    public string FlagDescription { get { return flagDescription; } }

    [SerializeField]
    private string leaderTraits;
    public string LeaderTraits { get { return leaderTraits; } }

    [SerializeField]
    private string nationalTraitName;
    public string NationalTraitName { get { return nationalTraitName; } }

    [SerializeField]
    private string nationalTraitDescription;
    public string NationalTraitDescription { get { return nationalTraitDescription; } }

    [SerializeField]
    private string uniqueUnitName;
    public string UniqueUnitName { get { return uniqueUnitName; } }

    [SerializeField]
    private string uniqueUnitDescription;
    public string UniqueUnitDescription { get { return uniqueUnitDescription; } }

    [SerializeField]
    private bool metByPlayer = false;
    public bool MetByPlayer { get { return metByPlayer; } set { metByPlayer = value; } }

    [SerializeField]
    private bool atPeaceWithPlayer = true;
    public bool AtPeaceWithPlayer { get { return atPeaceWithPlayer; } set { atPeaceWithPlayer = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FactionInit(FactionData data)
    {
        nation = data.nation;
        displayName = data.displayName;
        isEuropean = data.isEuropean;
        flagIcon = data.flagIcon;
        shieldIcon = data.shieldIcon;
        unitIcon = data.unitIcon;
        townIcon = data.townIcon;
        isTropicalNatives = data.isTropicalNatives;
        leaderSprite = data.leaderSprite;
        leaderName = data.leaderName;
        capitalName = data.capitalName;
        flagDescription = data.flagDescription;
        leaderTraits = data.leaderTraits;
        nationalTraitName = data.nationalTraitName;
        nationalTraitDescription = data.nationalTraitDescription;
        uniqueUnitName = data.uniqueUnitName;
        uniqueUnitDescription = data.uniqueUnitDescription;
    }
}
