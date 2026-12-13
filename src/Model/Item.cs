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
    public Pizza()
    {
        this.name = "Pizza";
        this.itemType = ItemType.consumable;
        this.cooldown = 0;
    }

}

public class Crack : Item
{
    public Crack()
    {
        this.name = "Crack";
        this.itemType = ItemType.consumable | ItemType.fightConsumable;
        this.cooldown = 3;
    }
}
