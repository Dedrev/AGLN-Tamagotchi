using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Item
{
    public string? name;
    public string? description;
    public ItemType itemType;
    public uint cooldown;
    public uint buffTime;

    public virtual void useItem(Player player)
    { }
}


public class Pizza : Item
{
    public Pizza()
    {
        this.name = "Pizza";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    public void useItem(Player player)
    {
        player.tamagotchi.hunger += 30;
    }

}

public class Crack : Item
{
    public Crack()
    {
        this.name = "Crack";
        this.itemType = ItemType.FightConsumable;
        this.cooldown = 3;
    }
}
