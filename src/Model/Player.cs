using AGLN_Tamagotchi.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace AGLN_Tamagotchi.Model;


public class Player
{
    public int Id { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public List<Item> items { get; set; } = new() { new Dirt() };
    public int currentActive { get; set; } = 0;
    public List<Tamagotchi> tamagotchis { get; set; } = new();
    [NotMapped]
    public Tamagotchi activeTamagotchi { get => tamagotchis[currentActive]; set => tamagotchis[currentActive] = value; }
}
