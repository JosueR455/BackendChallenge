using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    //DE aquí
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }
    // hasta aquí es inecesario
    [HttpGet(Name = "GetWeatherForecast")] //https://localhost:7035/WeatherForecast
    public IEnumerable<WeatherForecast> Get() //Devuelve una lista de objetos weatherForecast
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }

    [HttpPost]
    public string Post([FromBody] WeatherForecast forecast)
    {
        return $"El clima de hoy es {forecast.Summary},{forecast.TemperatureC}";
    }
    /*Debe tener un weatherForecast como body:
     Ejemplo: {
        "date": "2025-09-11",
        "temperatureC": 7,
        "temperatureF": 44,
        "summary": "Cool"
    }
    */
    [HttpPut("{id}")] //Los parametros aca son luego del url /8
    public string Put([FromBody] WeatherForecast forecast, [FromQuery] int id)
    {
        return $"vamos a modificar el clima de hoy es {forecast.Summary},{forecast.TemperatureC}, el id fue {id}";
    }
    /* Put pide un id y tambien un weatherForecast como body
     Ejemplo:https://localhost:7035/WeatherForecast/4
     Ejemplo: {
        "date": "2025-09-11",
        "temperatureC": 7,
        "temperatureF": 44,
        "summary": "Cool"
     }
     */

    [HttpDelete]
    public string Delete([FromQuery] int id, [FromQuery] string operation)
    {
        return $"vamos a eliminar el clima de hoy {id} operacion {operation}";
    }
    /* Aca pide un id desde el QueryString
     Ejemplo: https://localhost:7035/WeatherForecast?id=4&operation=delete
     */

    [HttpDelete("Delete/{id}")]
    public string DeleteFromURL(int id)
    {
        return $"vamos a eliminar el clima de hoy desde el URL {id}";
    }
    /*
     esta es con forma completa, es decir https://localhost:7035/WeatherForecast/Delete/4
     */
}
/*
 https://localhost:7035/WeatherForecast parametro de url sera /4 mientras que parametro de querystring es ?id=4

Existen 2 tipos de mensajes http. Hay request y response. estos se conforman de header y body

 */