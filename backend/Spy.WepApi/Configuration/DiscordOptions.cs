using System.ComponentModel.DataAnnotations;

namespace Spy.WepApi.Configuration;

public class DiscordOptions
{
    [Required]
    public string ClientId { get; set; } = null!;
    
    [Required]
    public string ClientSecret { get; set; } = null!;
}