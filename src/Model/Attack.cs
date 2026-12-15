using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;
namespace AGLN_Tamagotchi.Model;


public class Attack
{
    public string name = "Punch";
    // defines how often a Attack can be used
    public int usage = 20;

    public ElementType elementType = ElementType.Normal;
    // base damage
    public float damage = 10;

    public static Attack getRandomAttack()
    {
        int randomValueIndex = Random.Shared.Next(0, RandomNames.AttackNames.Count);
        float randDamageValue = Random.Shared.NextSingle();
        (string name, ElementType elementType) = RandomNames.AttackNames[randomValueIndex];
        return new()
        {
            name = name,
            elementType = elementType,
            damage = 20 * randDamageValue
        };
    }
}


public class FireBall : Attack
{

    public FireBall()
    {
        this.elementType = ElementType.Fire;
        this.damage = 20;
    }
}

public class RandomAttack : Attack
{
    public RandomAttack()
    {

    }
}
