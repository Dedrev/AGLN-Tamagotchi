namespace AGLN_Tamagotchi.State;

[Flags]
public enum PassiveEffect
{
    None = 0,
    Burning = 0b1,
    Poisonen = 1 << 2,
    Frozen = 1 << 3,
    Bleeding = 1 << 4,
    Malnourisht = 1 << 5,
    Confused = 1 << 6,
    Horny = 1 << 7,
    High = 1 << 8,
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

public enum ItemType
{
    Consumable,
    Accessory,
    FightConsumable,
}
