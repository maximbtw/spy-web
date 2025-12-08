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

    private readonly ConcurrentDictionary<GameDataPuckType, List<IDataPuckItem>> _index = new();

    private readonly FrozenDictionary<GameDataPuckType, string> _dataPuckTypeToResourceName =
        new Dictionary<GameDataPuckType, string>
        {
            { GameDataPuckType.DotaHeroes, "Spy.WepApi.Data.dota2_heroes.json" },
        }.ToFrozenDictionary();

    public List<T> GetData<T>(GameDataPuckType type) where T : IDataPuckItem
    {
        if (_index.TryGetValue(type, out List<IDataPuckItem>? list))
        {
            return list.Cast<T>().ToList();
        }

        string json = GetResourceStringFromResourceByName(_dataPuckTypeToResourceName[type]);
        var result = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);

        _index[type] = result!.Cast<IDataPuckItem>().ToList();

        return result!;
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