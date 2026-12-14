using Terminal.Gui.Views;
using Terminal.Gui.ViewBase;
namespace AGLN_Tamagotchi.Model;

public class Render : Window
{
    protected List<View> windowComponents = new();

    public void renderComponents()
    {
        this.Add([.. this.windowComponents]);
    }
}
