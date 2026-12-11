
namespace AGLN_Tamagotchi.Tools;

public class AsciiTools
{
    public static string getAscii(string type, string name)
    {
        var artPath = Path.Combine(AppContext.BaseDirectory, "src", "Assets", type, name);
        return File.ReadAllText(artPath);
    }

}
