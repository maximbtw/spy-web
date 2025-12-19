using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;

namespace Spy.WepApi.Services;

public class DataPuckService : IDataPuckService
{
    private readonly Assembly _currentAssembly = Assembly.GetExecutingAssembly();

    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly ConcurrentDictionary<GameDataPuck, List<IDataPuckItem>> _index = new();
    private readonly ILogger<DataPuckService> _logger;

    private readonly FrozenDictionary<GameDataPuck, string> _dataPuckTypeToResourceName =
        new Dictionary<GameDataPuck, string>
        {
            { GameDataPuck.DotaHeroes, "Spy.WepApi.Data.dota2_heroes.json" },
        }.ToFrozenDictionary();

    public DataPuckService(ILogger<DataPuckService> logger)
    {
        _logger = logger;
    }

    public List<T> GetData<T>(GameDataPuck type) where T : IDataPuckItem
    {
        if (_index.TryGetValue(type, out List<IDataPuckItem>? list))
        {
            return list.Cast<T>().ToList();
        }

        try
        {
            string json = GetResourceStringFromResourceByName(_dataPuckTypeToResourceName[type]);
            var result = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);

            _index[type] = result!.Cast<IDataPuckItem>().ToList();

            return result!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load data puck for type {DataPuckType}", type);
            throw;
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