using Microsoft.AspNetCore.Mvc;
using Spy.WepApi.Interfaces;
using Spy.WepApi.Models;

namespace Spy.WepApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly IDataPuckService _dataPuckService;

    public DataController(IDataPuckService dataPuckService)
    {
        _dataPuckService = dataPuckService;
    }

    [HttpGet("dota2-heroes")]
    public IActionResult GetDota2Data()
    {
        List<Dota2Hero> data = _dataPuckService.GetData<Dota2Hero>(GameDataPuckType.DotaHeroes);
        
        return Ok(data);
    }
}
