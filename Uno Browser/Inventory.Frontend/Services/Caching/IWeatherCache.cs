using WeatherForecast = Inventory.Frontend.DataContracts.WeatherForecast;

namespace Inventory.Frontend.Services.Caching;

public interface IWeatherCache
{
    ValueTask<IImmutableList<WeatherForecast>> GetForecast(CancellationToken token);
}
