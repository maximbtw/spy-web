using Spy.WepApi.Models;

namespace Spy.WepApi.Interfaces;

public interface IDataPuckService
{
    List<T> GetData<T>(GameDataPuckType type) where T : IDataPuckItem;
}