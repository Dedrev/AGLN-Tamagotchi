using System.Numerics;
using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;

namespace AGLN_Tamagotchi.Model;

public class Tamagotchi
{
    public string? name;
    public float hunger = 0;
    public float health = 100;
    public float drunkness = 0;
    public float fun = 100;
    public float sleepyness = 0;

    public uint level = 1;

    // BattleStats
    float luck = 1;
    float strength = 1;
    float speed = 1;
    float defense = 1;
    float elementalDefense = 1;

    // Emotional tendencies
    float happines = 1;
    float sadness = 1;
    float bridfull = 1;
    float slothfull = 1;

    bool unconscouis = false;
    bool dead = false;

    public Attack[] attacks = new Attack[4];

    PassiveEffect passiveEffects;
    ElementType elementType;

    void updateStats()
    {
        health -=
          0.5f *
          // passiveDamage
          //
          // Fire
          ((passiveEffects & PassiveEffect.Burning) != 0 ?
           TypeChart.ElementEffectivness(ElementType.Fire, elementType) : 1f) *
           // Poisnon
           ((passiveEffects & PassiveEffect.Poisonen) != 0 ?
           TypeChart.ElementEffectivness(ElementType.Poison, elementType) : 1f) *
           // Ice
           ((passiveEffects & PassiveEffect.Frozen) != 0 ?
           TypeChart.ElementEffectivness(ElementType.Ice, elementType) : 1f) *
           // Bug
           ((passiveEffects & PassiveEffect.Bleeding) != 0 ?
           TypeChart.ElementEffectivness(ElementType.Bug, elementType) : 1f);

    }

    public AttackSuccess damage(Attack attack)
    {
        float critChance = (Random.Shared.NextSingle() > (0.03 * this.luck)) ? 1f : 0f;
        float critDamage = critChance * attack.damage * 0.4f;
        float relDamage = attack.damage * TypeChart.ElementEffectivness(attack.elementType, this.elementType) + critDamage;
        this.health -= health;
        return critChance == 0f ? AttackSuccess.Critical : AttackSuccess.Hit;
    }

    public AttackSuccess attack(Tamagotchi tamagotchi, Attack attack)
    {

        this.sleepyness += 2;

        float synergy = (float)(elementType & attack.elementType) * 1.5f;
        Attack tmpAttack = attack;

        PassiveEffect selfHurting = passiveEffects & (PassiveEffect.Confused | PassiveEffect.High);
        PassiveEffect incap = passiveEffects & PassiveEffect.Horny;

        float randVal = Random.Shared.NextSingle();

        // 
        if (selfHurting > 0 && randVal < 0.1 * BitOperations.PopCount((uint)selfHurting))
        {
            this.damage(attack);
            return AttackSuccess.SelfHurting;
        }
        if (incap > 0 && randVal < 0.1)
        {
            return AttackSuccess.Missed;
        }

        tamagotchi.damage(attack);
        return AttackSuccess.Hit;
    }
}

public class PunPun : Tamagotchi
{
    public string? name = "PunPun";
    public float hunger = 0;
    public float health = 100;
    public float drunkness = 0;

    public uint level = 1;

    // BattleStats
    float luck = 1;
    float strength = 1;
    float speed = 1;
    float defense = 1;
    float elementalDefense = 1;

    // Emotional tendencies
    float happines = 1;
    float sadness = 1;
    float bridfull = 1;
    float slothfull = 1;

    bool unconscouis = false;
    bool dead = false;

    public PunPun()
    {
        this.attacks = new Attack[]{
          new Attack(),
          new Attack(),
          new Attack(),
          new Attack(),
        };
    }

}
