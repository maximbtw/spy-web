using System.ComponentModel.DataAnnotations;

namespace Spy.WepApi.Configuration;

public class ApiConfigurationUrls
{
    [Required]
    public string Web { get; set; } = null!;
}