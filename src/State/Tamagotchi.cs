namespace AGLN_Tamagotchi.State;

[Flags]
public enum PassiveEffect
{
    // im pretty smarty panty
    Alive = 0b0,
    Dead = 0b1,
    Unconscouis = 1 << 2,
    Burning = 1 << 3,
    Poisonen = 1 << 4,
    Frozen = 1 << 5,
    Bleeding = 1 << 6,
    Malnourisht = 1 << 7,
    Confused = 1 << 8,
    Horny = 1 << 9,
    High = 1 << 10,
    Sluggish = 1 << 11,
    Deppressed = 1 << 12,
}

public enum ElementType
{
    Normal,
    Fire,
    Water,
    Electric,
    Grass,
    Ice,
    Fighting,
    Poison,
    Ground,
    Flying,
    Psychic,
    Bug,
    Rock,
    Ghost,
    Dragon,
    Dark,
    Steel,
    Fairy,
}

public enum ActionSuccess
{
    // Examples
    // Damage 
    Success,
    // Critcal Damage
    CriticalSuccess,
    // Miss
    Failure,
    // SelfHurting etc
    CriticalFailure,

}

public enum SpecialTraits
{
    Narr,
    Magier,
    GrosseMutter,
    Mutter,
    Vater,
    Schamane,
    Verbindung,
    Wagen,
    Ueberfluss,
    Eremit,
    Zeit,
    Schaffenskraft,
    Opfer,
    Tod,
    Quelle,
    Deamon,
    Menhir,
    Stern,
    Mond,
    Sonne,
    Beute,
    Welt,
}

[Flags]
public enum ItemType
{
    Fight = 0b1,
    Accessory = 1 << 2,
    Consumable = 1 << 3,
}
