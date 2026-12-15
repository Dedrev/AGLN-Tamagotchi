
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Views;

namespace AGLN_Tamagotchi.Controller;


public class ViewRouter : Render
{
    public Dictionary<string, WindowView> windows = new();

    public string? current;

    public ViewRouter(AppDbContext dbContext) : base(dbContext) { }

    public void renderRoute(string route)
    {
        this.current = route;
        this.renderWindowView(windows[route]);
        this.refreshCurrentView();
    }

    public WindowView? getCurrentView()
    {
        return current != null ? this.windows[current] : null;
    }

    public void rerenderComponent(View component, int index)
    {
        this.Remove(getCurrentView().components[index]);
        this.Add(component);
        getCurrentView().components[index] = component;
    }

    public void refreshCurrentView()
    {
        getCurrentView().refresh();
    }

    public void savePlayerData(Player player)
    {
        db.Players.Update(player);
        db.SaveChanges();
    }
}
