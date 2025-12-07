using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Text.Json;
using Spy.WepApi.Models;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DataController : ControllerBase
{
    private readonly Assembly _currentAssembly =   Assembly.GetExecutingAssembly();
    
    private readonly ILogger<DataController> _logger;
    private static List<Dota2Hero>? _cachedCharacters;

    public DataController(ILogger<DataController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{type}")]
    public IActionResult Get(GameDataPuckType type)
    {
        try
        {
            if (_cachedCharacters != null)
            {
                return Ok(_cachedCharacters);
            }

            string json;
            if (type == GameDataPuckType.DotaHeroes)
            {
                json = GetResourceStringFromResourceByName(@"Spy.WepApi.Data.dota2_heroes.json");    
            }
            else
            {
                throw new NotImplementedException();
            }
            

            var characters = JsonSerializer.Deserialize<List<Dota2Hero>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (characters == null)
            {
                return BadRequest(new { message = "Failed to parse characters file" });
            }

            _cachedCharacters = characters;
            _logger.LogInformation("Loaded {Count} characters from embedded resource", characters.Count);
            return Ok(characters);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading characters");
            return StatusCode(500, new { message = "Error loading characters", error = ex.Message });
        }
    }
    
    private string GetResourceStringFromResourceByName(string resourceName)
    {
        string? resourceFullName = _currentAssembly
            .GetManifestResourceNames()
            .FirstOrDefault(resource => resource.Contains(resourceName));
    
        if (string.IsNullOrEmpty(resourceFullName))
        {
            throw new InvalidOperationException("Could not find resource: " + resourceFullName);
        }
    
        Stream? stream = _currentAssembly.GetManifestResourceStream(resourceFullName);
        if (stream == null)
        {
            throw new InvalidOperationException("Failed to get resource stream: " + resourceFullName);
        }
    
        using var reader = new StreamReader(stream);
        string content = reader.ReadToEnd();
    
        return content;
    }
}

