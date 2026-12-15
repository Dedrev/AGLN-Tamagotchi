using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Tools;

public static class RandomNames
{
    public static readonly List<string> TamagotchiNames = new()
    {
    "Mochi", "Kuro", "Piko", "Nori", "Tama",
    "Zuzu", "Boba", "Lumi", "Kiki", "Momo",
    "Puff", "Riku", "Sora", "Yuki", "Chibi",
    "Pip", "Milo", "Neko", "Tofu", "Fuzz",
    "Gloop", "Bibi", "Koda", "Pebble", "Snug",
    "Wisp", "Zappy", "Nibble", "Dango", "Hana",
    "Glim", "Pogo", "Mimi", "Taro", "Sprout",
    "Fizzy", "Kumo", "Plum", "Bramble", "Nugget",
    "Puddle", "Ember", "Sparky", "Clover", "Poko",
    "Mallow", "Binx", "Yuzu", "Fluff", "Gizmo"
    };

    public static string GetRandomTamaName()
    {
        int rand = Random.Shared.Next(0, TamagotchiNames.Count);
        return TamagotchiNames[rand];
    }

    public static ElementType getRandomType()
    {
        string[] names = Enum.GetNames<ElementType>();
        int randInt = Random.Shared.Next(0, names.Length);
        return Enum.Parse<ElementType>(names[randInt]);
    }

    public static readonly List<(string Name, ElementType Type)> AttackNames =
    [
        // Normal
        ("Tackle", ElementType.Normal),
    ("Quick Slash", ElementType.Normal),
    ("Hyper Beam", ElementType.Normal),

    // Fire
    ("Ember Spark", ElementType.Fire),
    ("Blaze Vortex", ElementType.Fire),
    ("Inferno Flare", ElementType.Fire),

    // Water
    ("Aqua Jet", ElementType.Water),
    ("Tidal Wave", ElementType.Water),
    ("Hydro Cannon", ElementType.Water),

    // Electric
    ("Thunder Shock", ElementType.Electric),
    ("Volt Surge", ElementType.Electric),
    ("Plasma Bolt", ElementType.Electric),

    // Grass
    ("Razor Leaf", ElementType.Grass),
    ("Vine Lash", ElementType.Grass),
    ("Solar Bloom", ElementType.Grass),

    // Ice
    ("Frost Shard", ElementType.Ice),
    ("Glacier Crash", ElementType.Ice),
    ("Blizzard Nova", ElementType.Ice),

    // Fighting
    ("Power Punch", ElementType.Fighting),
    ("Seismic Kick", ElementType.Fighting),
    ("Aura Strike", ElementType.Fighting),

    // Poison
    ("Venom Fang", ElementType.Poison),
    ("Acid Spray", ElementType.Poison),
    ("Toxic Cloud", ElementType.Poison),

    // Ground
    ("Mud Shot", ElementType.Ground),
    ("Earth Shatter", ElementType.Ground),
    ("Tectonic Slam", ElementType.Ground),

    // Flying
    ("Gust Wing", ElementType.Flying),
    ("Aero Dive", ElementType.Flying),
    ("Sky Tempest", ElementType.Flying),

    // Psychic
    ("Mind Pulse", ElementType.Psychic),
    ("Psyshock Wave", ElementType.Psychic),
    ("Astral Rift", ElementType.Psychic),

    // Bug
    ("Bug Bite", ElementType.Bug),
    ("Silk Snare", ElementType.Bug),
    ("Swarm Fury", ElementType.Bug),

    // Rock
    ("Stone Toss", ElementType.Rock),
    ("Boulder Crush", ElementType.Rock),
    ("Meteor Slide", ElementType.Rock),

    // Ghost
    ("Shadow Claw", ElementType.Ghost),
    ("Phantom Wail", ElementType.Ghost),
    ("Soul Drain", ElementType.Ghost),

    // Dragon
    ("Dragon Breath", ElementType.Dragon),
    ("Scale Rend", ElementType.Dragon),
    ("Draco Comet", ElementType.Dragon),

    // Dark
    ("Night Slash", ElementType.Dark),
    ("Shadow Ambush", ElementType.Dark),
    ("Eclipse Bite", ElementType.Dark),

    // Steel
    ("Iron Tail", ElementType.Steel),
    ("Chrome Edge", ElementType.Steel),
    ("Magnet Crash", ElementType.Steel),

    // Fairy
    ("Pixie Dust", ElementType.Fairy),
    ("Moonlight Beam", ElementType.Fairy),
    ("Starlight Charm", ElementType.Fairy),
];
}
