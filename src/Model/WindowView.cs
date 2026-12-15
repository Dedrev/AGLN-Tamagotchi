using Terminal.Gui.ViewBase;

namespace AGLN_Tamagotchi.Model;


public class WindowView : View
{

    public List<View> components = new();
    public WindowView()
    {
        this.Title = "Another Test";
        this.X = 0;
        this.Y = 0;
        this.Width = Dim.Fill();
        this.Height = Dim.Fill();
    }

    public virtual void refresh() { }

    public virtual bool update() { return true; }
}
