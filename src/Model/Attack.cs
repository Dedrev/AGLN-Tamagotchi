using AGLN_Tamagotchi.State;
using AGLN_Tamagotchi.Tools;
namespace AGLN_Tamagotchi.Model;


public class Attack
{
    public int Id { get; set; }
    public string name { get; set; } = "Punch";
    // defines how often a Attack can be used
    public int usage { get; set; } = 20;

    public ElementType elementType { get; set; } = ElementType.Normal;
    // base damage
    public float damage { get; set; } = 10;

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
