using Terminal.Gui.App;
using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Controller;
using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Views.Components;
using AGLN_Tamagotchi.Views.Components.Boxes;

namespace AGLN_Tamagotchi.Views;

public class BattleView : WindowView
{
    public Player player;

    public ViewRouter router;

    public Model.Tamagotchi enemy;

    public BattleView(ViewRouter viewRouter, Player player)
    {
        this.player = player;
        this.enemy = new Model.RandomTamagotchi(player.activeTamagotchi);
        this.router = viewRouter;

        View playerStats = drawStats(player.activeTamagotchi);
        View enemyStats = Stats.createStandardStats(viewRouter, player.activeTamagotchi);
        enemyStats.X = Pos.Right(playerStats);

        components = new() {
        playerStats,
            TextBox.createConversationTextbox(viewRouter, "Ein wildes Tier ist Erschienen was willst du machen?"),
            new Ascii("Dev", "CoolestGuy.txt")
            {
                X = Pos.Center() - 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            new Ascii("Dev", "CoolestGuy.txt")
            {
                X = Pos.Center() + 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            enemyStats,
            playerStats,
            drawMainMenue(viewRouter, player, enemy),
        };

        foreach (View component in components)
            this.Add(component);
    }

    override
    public bool update()
    {
        if ((player.activeTamagotchi.passiveEffects & State.PassiveEffect.Dead) != 0)
        {
            initiateDeathResponse();
            return false;
        }
        return true;
    }

    public void initiateDeathResponse()
    {
        router.RemoveAll();
        router.rerenderComponent(TextBox.createConversationTextbox(router, "Was zum Fick???\n Warum holst du ein Totes Tier mit zum Kampf.\nVergiss es ich keampfe nich gegen so einen Soziopathen.\n(Wiederbelebungsmittel wurde fallengelassen)"), 1);
        Button item = new()
        {
            Text = new Ascii("Items", "Pie").Text,
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto(),
        };
        item.Accepted += (_, _) =>
        {
            router.renderRoute("Tamagotchi");
            Item item = player.items.Find(p => p is Revive);
            if (item != null)
            {
                return;
            }
            player.items.Add(new Revive());
        };
        router.Add(item);
    }

    public View drawStats(Model.Tamagotchi tamagotchi)
    {
        return Stats.createStandardStats(router, tamagotchi);
    }

    public View drawInventory(View parent)
    {
        List<Button> buttons = new();
        foreach (Item item in player.items!)
        {
            if ((item.itemType & State.ItemType.Fight) == 0)
                continue;

            Button button = new()
            {
                Title = item.name + $" ({item.itemType.ToString()})" ?? "Void",
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto()
            };

            button.Accepted += (_, _) =>
            {
                item.useItem(player);
                router.rerenderComponent(drawStats(player.activeTamagotchi), 0);
            };
            buttons.Add(button);
        }

        return InventoryBox.createStandardInventory(router, buttons.ToArray(), parent);
    }

    public View drawMainMenue(ViewRouter router, Player player, Model.Tamagotchi enemy)
    {
        Button attackButton = new()
        {
            Title = "Attackieren",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };

        attackButton.Accepted += (_, _) =>
        {
            router.rerenderComponent(drawAttackMenue(router, player, enemy), 2);

        };
        Button inventoryButton = new()
        {
            Title = "Inventar",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        inventoryButton.Accepted += (_, _) =>
        {
            inventoryButton.Enabled = false;
            View invent = drawInventory(inventoryButton);
            router.Add(invent);
        };
        Button sleepButton = new()
        {
            Title = "Schlafen",
            X = Pos.Center(),
            Y = Pos.Center(),
            Height = Dim.Auto(),
            Width = Dim.Auto()
        };
        sleepButton.Accepted += (_, _) =>
        {
            player.activeTamagotchi.sleep();
            router.rerenderComponent(drawStats(player.activeTamagotchi), 0);
        };

        Button[] buttons = { attackButton, inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }

    public View drawAttackMenue(Window window, Player player, Model.Tamagotchi enemy)
    {
        List<Button> buttons = new();
        foreach (Attack attack in player.activeTamagotchi.attacks)
        {
            Button button = new()
            {
                Title = attack.name + $" ({attack.elementType.ToString()})" ?? "Void",
                X = Pos.Center(),
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto()
            };

            button.Accepted += (_, _) =>
            {
                player.activeTamagotchi.attack(enemy, attack);
                router.rerenderComponent(drawStats(enemy))
            };
            buttons.Add(button);
        }

        return SelectBox.createStdSelectBox(window, buttons.ToArray());
    }
}
