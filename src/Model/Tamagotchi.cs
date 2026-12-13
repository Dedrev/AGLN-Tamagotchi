using System.Numerics;
using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;

namespace AGLN_Tamagotchi.Model;

public class Tamagotchi
{
    string? name;
    float hunger;
    float health;
    float drunkness;

    uint level;

    // BattleStats
    float luck;
    float strength;
    float speed;
    float defense;
    float elementalDefense;

    // Emotional tendencies
    float happines;
    float sadness;
    float bridfull;
    float slothfull;

    bool unconscouis;
    bool dead;

    Attack[] attacks = new Attack[4];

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

    private AttackSuccess attack(Tamagotchi tamagotchi, Attack attack)
    {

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
