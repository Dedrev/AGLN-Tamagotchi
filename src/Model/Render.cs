using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
using Terminal.Gui.App;

using AGLN_Tamagotchi.Data;

namespace AGLN_Tamagotchi.Model;

public class Render : Window
{
    protected AppDbContext db;


    public Render(AppDbContext db)
    {
        this.db = db;
        // Borders allready there.
        this.Border.LineStyle = Terminal.Gui.Drawing.LineStyle.Dotted;
    }

    public void renderWindowView(WindowView view)
    {
        this.RemoveAll();
        view.SetNeedsLayout();
        this.Add(view);
        this.SetNeedsLayout();
        this.SetNeedsDraw();
    }
}
