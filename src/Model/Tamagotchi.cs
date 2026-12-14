using System.Numerics;
using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;

namespace AGLN_Tamagotchi.Model;

public class Tamagotchi
{
    public string name = "ERROR";
    public float hunger = 0;
    public float health = 100;
    public float drunkness = 0;
    public float sleepyness = 0;

    public uint level = 1;

    // BattleStats
    float luck = 1;
    float strength = 1;
    float speed = 1;
    float defense = 1;
    float elementalDefense = 1;

    // Emotional tendencies
    public float happiness = 100;
    public float sadness = 0;
    public float bridfull = 50;
    public float slothfull = 50;

    public Attack[] attacks = new Attack[4];

    PassiveEffect passiveEffects;
    ElementType elementType;

    // ngl pretty op
    void updatePassiveDamage()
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

    void checkStates()
    {
        // State Checks 
        // Hunger 
        if (hunger > 100)
            passiveEffects |= PassiveEffect.Unconscouis;
        else if (hunger > 200)
            passiveEffects |= PassiveEffect.Dead;
        else if (hunger <= 0)
            passiveEffects |= PassiveEffect.Malnourisht;
        else if (hunger < -50)
            passiveEffects |= PassiveEffect.Dead;
        else
            passiveEffects &= ~(PassiveEffect.Unconscouis | PassiveEffect.Malnourisht);

        // Sleepyness
        if (sleepyness > 100)
            passiveEffects |= PassiveEffect.Sluggish;
        else if (sleepyness > 200)
            passiveEffects |= PassiveEffect.Unconscouis;
        else
            passiveEffects &= ~(PassiveEffect.Sluggish | PassiveEffect.Unconscouis);
        // Happiness
        if (happiness == 0)
            passiveEffects |= PassiveEffect.Deppressed;
        else
            passiveEffects &= ~PassiveEffect.Deppressed;


        // Death State
        if (health == 0)
            passiveEffects |= PassiveEffect.Dead;

    }

    public void eat(float filling)
    {
        this.hunger -= filling;

    }

    public void play(float fullfilling)
    {
        this.happiness += fullfilling;
        if (this.happiness > 100)
            this.happiness = 100;
    }

    public void sleep()
    {
        this.sleepyness -= 30;
    }

    public ActionSuccess damage(Attack attack)
    {
        float critChance = (Random.Shared.NextSingle() > (0.03 * this.luck)) ? 1f : 0f;
        float critDamage = critChance * attack.damage * 0.4f;
        float relDamage = attack.damage * TypeChart.ElementEffectivness(attack.elementType, this.elementType) + critDamage;
        this.health -= health;
        return critChance == 0f ? ActionSuccess.CriticalSuccess : ActionSuccess.Success;
    }

    public ActionSuccess attack(Tamagotchi tamagotchi, Attack attack)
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
            return ActionSuccess.CriticalFailure;
        }
        if (incap > 0 && randVal < 0.1)
        {
            return ActionSuccess.Failure;
        }

        return tamagotchi.damage(attack);
    }
}

public class PunPun : Tamagotchi
{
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

        this.name = "PunPun";
        this.hunger = 50;
        this.attacks = new Attack[]{
          new Attack(),
          new Attack(),
          new Attack(),
          new Attack(),
        };
    }
}
