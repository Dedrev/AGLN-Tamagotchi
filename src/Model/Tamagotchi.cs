using AGLN_Tamagotchi.State;

namespace AGLN_Tamagotchi.Model;

public class Tamagotchi : Rasse
{
    string? name;
    float hunger;
    float health;
    bool unconscouis;
    bool dead;

    Attack[] attacks = new Attack[4];

    PassiveDamage passiveDamage;
    ElementType eleemntType;

    void damage(Attack attack)
    {

    }
}
