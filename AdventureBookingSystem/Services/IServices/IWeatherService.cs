using Domain.Models;

namespace AdventureBookingSystem.Services.IServices
{
    public interface IWeatherService
    {
        Task<WeatherResult> CheckWeatherAsync(DateTime date, string location);
    }
}
