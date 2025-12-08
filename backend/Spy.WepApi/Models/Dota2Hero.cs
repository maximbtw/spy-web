using System.Text.Json.Serialization;
using Spy.WepApi.Interfaces;

namespace Spy.WepApi.Models;

public class Dota2Hero : IDataPuckItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("localized_name")]
    public string LocalizedName { get; set; } = string.Empty;

    [JsonPropertyName("primary_attr")] 
    public string PrimaryAttribute { get; set; } = string.Empty;

    [JsonPropertyName("attack_type")]
    public string AttackType { get; set; }= string.Empty;

    [JsonPropertyName("roles")] 
    public List<string> Roles { get; set; } = new();

    [JsonPropertyName("legs")]
    public int Legs { get; set; }
    
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("imageUrl")]
    public string ImageUrl { get; set; } = string.Empty;
}

