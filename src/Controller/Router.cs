
using Terminal.Gui.ViewBase;

using AGLN_Tamagotchi.Model;
using AGLN_Tamagotchi.Data;
using AGLN_Tamagotchi.Views;

namespace AGLN_Tamagotchi.Controller;


public class ViewRouter : Render
{
    public Dictionary<string, WindowView> windows = new();

    public ViewRouter(AppDbContext dbContext) : base(dbContext) { }

    public void renderRoute(string route)
    {
        this.renderWindowView(windows[route]);
    }
}
