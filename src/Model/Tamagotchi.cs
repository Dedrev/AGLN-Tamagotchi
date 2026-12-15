using System.Numerics;
using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;
using AGLN_Tamagotchi.Views.Components;

namespace AGLN_Tamagotchi.Model;

public class Tamagotchi
{
    public int Id { get; set; }

    public string name { get; set; } = "ERROR";
    public float hunger { get; set; } = 0;
    public float health { get; set; } = 100;
    public float drunkness { get; set; } = 0;
    public float sleepyness { get; set; } = 0;

    public uint level { get; set; } = 1;

    // BattleStats
    public float luck { get; set; } = 1;
    public float strength { get; set; } = 1;
    public float speed { get; set; } = 1;
    public float defense { get; set; } = 1;
    public float elementalDefense { get; set; } = 1;

    // Emotional tendencies
    public float happiness { get; set; } = 100;
    public float sadness { get; set; } = 0;
    public float pridefull { get; set; } = 50;
    public float slothfull { get; set; } = 50;

    public List<Attack> attacks { get; set; } = new();

    public PassiveEffect passiveEffects { get; set; }
    public ElementType elementType { get; set; } = ElementType.Normal;

    public string asciiArt { get; set; } = Ascii.getAscii("Dev", "CoolestGuy.txt");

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

    public void checkStates()
    {
        // State Checks 
        // Hunger 
        if (hunger > 150)
            passiveEffects |= PassiveEffect.Dead;
        else if (hunger > 100)
        {
            passiveEffects |= PassiveEffect.Malnourisht;
            health -= 10;
        }
        else if (hunger < -200)
            health -= health;
        else if (hunger <= -100)
            passiveEffects |= PassiveEffect.Malnourisht;
        else
            passiveEffects &= ~(PassiveEffect.Unconscouis | PassiveEffect.Malnourisht);

        // Sleepyness
        if (sleepyness > 200)
            passiveEffects |= PassiveEffect.Unconscouis;
        else if (sleepyness > 100)
            passiveEffects |= PassiveEffect.Sluggish;
        else if (sleepyness < -40)
            passiveEffects |= PassiveEffect.Sluggish;
        else
            passiveEffects &= ~(PassiveEffect.Sluggish | PassiveEffect.Unconscouis);

        // Happiness
        if (happiness == 0)
            passiveEffects |= PassiveEffect.Deppressed;
        else
            passiveEffects &= ~PassiveEffect.Deppressed;


        // Death State
        if (health <= -50)
            passiveEffects |= PassiveEffect.Dead;
        else if (health <= 0)
            passiveEffects |= PassiveEffect.Unconscouis;
        else
            passiveEffects &= ~PassiveEffect.Dead;

    }
    public bool canTakeAction()
    {
        if ((passiveEffects & PassiveEffect.Dead) > 0)
            return false;

        return true;
    }

    public ActionSuccess eat(float filling)
    {
        if (!canTakeAction())
            return ActionSuccess.Failure;

        this.hunger -= filling;
        this.checkStates();

        return ActionSuccess.Success;
    }

    public ActionSuccess play(float fullfilling)
    {
        if (!canTakeAction())
            return ActionSuccess.Failure;

        this.happiness += fullfilling;
        if (this.happiness > 100)
            this.happiness = 100;

        this.checkStates();

        return ActionSuccess.Success;
    }

    public bool sleep()
    {
        if (!canTakeAction() || sleepyness <= -100)
            return false;
        this.sleepyness -= 30;
        this.happiness -= 5;
        this.checkStates();

        return true;
    }

    public ActionSuccess damage(Attack attack)
    {
        float critChance = (Random.Shared.NextSingle() > (0.03 * this.luck)) ? 1f : 0f;
        float critDamage = critChance * attack.damage * 0.4f;
        float relDamage = attack.damage * TypeChart.ElementEffectivness(attack.elementType, this.elementType) + critDamage;
        this.health -= relDamage / (this.level * this.defense * 0.9f);
        this.happiness -= 0.01f * relDamage;
        this.sleepyness += 0.03f * relDamage;
        return critChance == 0f ? ActionSuccess.CriticalSuccess : ActionSuccess.Success;
    }

    public ActionSuccess attack(Tamagotchi tamagotchi, Attack attack)
    {

        this.sleepyness += 3;

        float synergy = (float)(elementType & attack.elementType) * 1.2f;
        float statDamage = (float)(this.strength * this.level) * 0.7f;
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

    public void applyNegligence(int days)
    {
        this.hunger -= days * 6;
        this.health -= days * 1;
        this.happiness -= days * 8;
    }

    public static Tamagotchi returnTamagotchi()
    {
        return new();
    }
}

public class PunPun : Tamagotchi
{
    public PunPun()
    {
        this.name = "PunPun";
        this.hunger = 50;
        this.attacks = new(){
          new Attack(),
          new Attack(),
          new Attack(),
          new Attack(),
        };
    }
}

public class RandomTamagotchi : Tamagotchi
{
    public RandomTamagotchi(Tamagotchi? example)
    {
        if (example == null)
        {

            this.name = RandomNames.GetRandomTamaName();
            this.strength += Random.Shared.NextSingle() * 2;
            this.defense += Random.Shared.NextSingle() * 2;
            this.speed += Random.Shared.NextSingle() * 2;
            this.elementalDefense += Random.Shared.NextSingle() * 2;
            this.luck += Random.Shared.NextSingle() * 2;

            this.asciiArt = Ascii.getRandomAscii();

            this.elementType = RandomNames.getRandomType();

            this.attacks = new(){
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
            };
            return;
        }

        this.name = RandomNames.GetRandomTamaName();
        this.strength = example.strength + Random.Shared.NextSingle() * 2;
        this.defense = example.defense + Random.Shared.NextSingle() * 2;
        this.speed = example.speed + Random.Shared.NextSingle() * 2;
        this.elementalDefense = example.elementalDefense + Random.Shared.NextSingle() * 2;
        this.luck = example.luck + Random.Shared.NextSingle() * 2;

        this.asciiArt = Ascii.getRandomAscii();

        this.elementType = RandomNames.getRandomType();

        this.attacks = new(){
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
              Attack.getRandomAttack(),
            };
    }
}
