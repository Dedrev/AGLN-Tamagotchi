using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Item
{
    public string? name;
    public string? description;
    public ItemType itemType;
    public uint cooldown;
    public uint buffTime;

    public void useItem()
    { }
}


public class Pizza : Item
{
    Pizza()
    {
        this.itemType = ItemType.consumable;
        this.cooldown = 0;
    }

    public void
}

public class Crack : Item
{
    Crack()
    {
        this.itemType = ItemType.consumable | ItemType.fightConsumable;
        this.cooldown = 3;
    }
}
