using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Item
{
    public string? name;
    public string? description;
    public ItemType itemType;
    public uint cooldown;
    public uint buffTime;
    public uint count;

    protected virtual void effect(Player player)
    {

    }

    public void useItem(Player player)
    {
        effect(player);
        if ((itemType & ItemType.Consumable) > 0)
        {
            count--;
        }
    }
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
    protected void effect(Player player)
    {
        player.tamagotchi.hunger += 30;
    }

}

public class Belt : Item
{
    public Belt()
    {
        this.name = "Belt";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.tamagotchi.fun += 30;
    }
}

public class Belt : Item
{
    public Belt()
    {
        this.name = "Belt";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.tamagotchi.fun += 30;
    }
}

public class Crack : Item
{
    public Crack()
    {
        this.name = "Crack";
        this.itemType = ItemType.Consumable | ItemType.Fight;
        this.cooldown = 3;
    }
}
