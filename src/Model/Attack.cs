using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Attack
{
    public string name = "Punch";
    // defines how often a Attack can be used
    public int usage = 20;

    public ElementType elementType = ElementType.Normal;
    // base damage
    public float damage = 10;
}


public class FireBall : Attack
{

    public FireBall()
    {
        this.elementType = ElementType.Fire;
        this.damage = 20;
    }
}
