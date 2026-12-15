using AGLN_Tamagotchi.State;
namespace AGLN_Tamagotchi.Model;


public class Item
{
    public int Id { get; set; }
    public string name { get; set; } = "ERROR";
    public string description { get; set; } = "ERROR";
    public ItemType itemType { get; set; } = ItemType.Consumable;
    public uint cooldown { get; set; } = 1;
    public uint buffTime { get; set; } = 1;
    public uint count { get; set; } = 1;

    protected virtual void effect(Player player)
    {

    }

    public void useItem(Player player)
    {
        if (count <= 0)
            return;

        effect(player);
        // if ((itemType & ItemType.Consumable) > 0)
        // {
        //     count--;
        // }
    }
}

public class Revive : Item
{
    public Revive()
    {
        this.name = "Wiederbelebungsmittel";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.health = 100;
        player.activeTamagotchi.sleepyness = 0;
        player.activeTamagotchi.hunger = 0;
        player.activeTamagotchi.drunkness = 0;
        player.activeTamagotchi.sadness = 100;
        player.activeTamagotchi.checkStates();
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
        this.itemType = ItemType.Accessory;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.play(67);
    }
}

public class Gun : Item
{
    public Gun()
    {
        this.name = "Glock 17";
        this.itemType = ItemType.Accessory;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi = new RandomTamagotchi(player.activeTamagotchi);
    }
}

public class AnimeFigure : Item
{
    public AnimeFigure()
    {
        this.name = "Anime Fiure";
        this.itemType = ItemType.Consumable;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.play(50);
    }
}

public class Dirt : Item
{
    public Dirt()
    {
        this.name = "Dirt";
        this.itemType = ItemType.Consumable;
        this.count = 1;
        this.cooldown = 0;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.eat(20);
        player.activeTamagotchi.play(-40);
        this.count += 1;
    }
}

public class Alcohol : Item
{
    public Alcohol()
    {
        this.name = "Alkohol";
        this.itemType = ItemType.Consumable | ItemType.Fight;
        this.cooldown = 3;
    }

    override
    protected void effect(Player player)
    {
        player.activeTamagotchi.drunkness += 10;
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
        player.activeTamagotchi.health -= 20;
        player.activeTamagotchi.happiness = 100;
    }
}
