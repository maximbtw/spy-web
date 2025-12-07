namespace Spy.WepApi.Models;

public class Dota2Hero
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LocalizedName { get; set; } = string.Empty;
    public string PrimaryAttr { get; set; } = string.Empty;
    public string AttackType { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public int Legs { get; set; }
    public string Url { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

