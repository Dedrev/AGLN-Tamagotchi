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

        View playerStats = drawStats(this.player.activeTamagotchi);
        View enemyStats = drawStats(enemy);
        enemyStats.X = Pos.Right(playerStats);

        View mainMenue = drawMainMenue(viewRouter, this.player, enemy);
        View attacksMenue = drawAttackMenue();
        attacksMenue.X = 35;
        components = new() {
            TextBox.createConversationTextbox(viewRouter, "Ein wildes Tier ist Erschienen was willst du machen?"),
            new Label()
            {
              Text=player.activeTamagotchi.asciiArt,
                X = Pos.Center() - 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            new Label()
            {
              Text=enemy.asciiArt,
                X = Pos.Center() + 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            playerStats,
            enemyStats,
            mainMenue,
            attacksMenue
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
    override
    public void refresh()
    {
        this.RemoveAll();
        View playerStats = drawStats(this.player.activeTamagotchi);
        View enemyStats = drawStats(enemy);
        enemyStats.X = Pos.Right(playerStats);

        View mainMenue = drawMainMenue(router, this.player, enemy);
        View attacksMenue = drawAttackMenue();
        attacksMenue.X = 35;
        components = new() {
            TextBox.createConversationTextbox(router, "Ein wildes Tier ist Erschienen was willst du machen?"),
            new Label()
            {
              Text=player.activeTamagotchi.asciiArt,
                X = Pos.Center() - 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            new Label()
            {
              Text=enemy.asciiArt,
                X = Pos.Center() + 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            playerStats,
            enemyStats,
            mainMenue,
            attacksMenue
        };
        foreach (View component in components)
            this.Add(component);
    }

    public void initiateDeathResponse()
    {
        router.RemoveAll();
        router.rerenderComponent(TextBox.createConversationTextbox(router, "Was zum Fick???\n Warum holst du ein Totes Tier mit zum Kampf.\nVergiss es ich keampfe nich gegen so einen Soziopathen.\n(Wiederbelebungsmittel wurde fallengelassen)"), 1);
        Button item = new()
        {
            Text = Ascii.getAscii("Items", "Pie"),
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
        };

        Button[] buttons = { inventoryButton, sleepButton };

        return SelectBox.createStdSelectBox(router, buttons);
    }

    public void getReward()
    {
        player.activeTamagotchi.level += 1;
    }
    public void startAttackResponse()
    {
        int randAttack = Random.Shared.Next(0, 4);
        enemy.attack(player.activeTamagotchi, enemy.attacks[randAttack]);
        View stats = new Stats(router, player.activeTamagotchi)
        {
            X = 0,
            Y = 0,
            Height = Dim.Auto(),
            Width = Dim.Auto()

        };
        router.rerenderComponent(stats, 3);
        if (player.activeTamagotchi.health < 0)
        {
            resetBattleGround();
            router.renderRoute("Tamagotchi");
        }
    }

    public void resetBattleGround()
    {
        enemy = new Model.RandomTamagotchi(player.activeTamagotchi);
        View playerStats = drawStats(this.player.activeTamagotchi);
        View enemyStats = drawStats(enemy);
        enemyStats.X = Pos.Right(playerStats);

        View mainMenue = drawMainMenue(router, this.player, enemy);
        View attacksMenue = drawAttackMenue();
        attacksMenue.X = 35;
        components = new() {
            TextBox.createConversationTextbox(router, "Ein wildes Tier ist Erschienen was willst du machen?"),
            new Label()
            {
              Text=player.activeTamagotchi.asciiArt,
                X = Pos.Center() - 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            new Label()
            {
              Text=enemy.asciiArt,
                X = Pos.Center() + 30,
                Y = Pos.Center(),
                Height = Dim.Auto(),
                Width = Dim.Auto(),
            },
            playerStats,
            enemyStats,
            mainMenue,
            attacksMenue
        };
    }

    public View drawAttackMenue()
    {
        List<Button> buttons = new();
        foreach (Attack attack in this.player.activeTamagotchi.attacks)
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
                View stats = new Stats(router, enemy)
                {
                    X = 35,
                    Y = 0,
                    Height = Dim.Auto(),
                    Width = Dim.Auto()

                };
                router.rerenderComponent(stats, 4);
                if (enemy.health <= 0)
                {
                    getReward();
                    resetBattleGround();
                    router.renderRoute("Tamagotchi");
                }
                startAttackResponse();

            };
            buttons.Add(button);
        }

        return SelectBox.createStdSelectBox(router, buttons.ToArray());
    }
}
