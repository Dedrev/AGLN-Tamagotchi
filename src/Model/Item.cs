using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Item
{
    public int Id { get; set; }
    public string name = "ERROR";
    public string description = "ERROR";
    public ItemType itemType;
    public uint cooldown;
    public uint buffTime;
    public uint count;

    protected virtual void effect(Player player)
    {

    }

    public void useItem(Player player)
    {
        if (count <= 0)
            return;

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
        player.activeTamagotchi.eat(40);
        File.WriteAllText("test.log", player.activeTamagotchi.hunger.ToString());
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
        player.activeTamagotchi.play(67);
    }
}

public class AnimeFigure : Item
{
    public AnimeFigure()
    {
        this.name = "Belt";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.play(50);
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

    override
      protected void effect(Player player)
    {
        player.activeTamagotchi.eat(-10);
        player.activeTamagotchi.happiness = 100;
    }
}
