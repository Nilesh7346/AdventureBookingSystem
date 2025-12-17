using AdventureBookingSystem.Services.IServices;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Repositories.Interfaces;

namespace AdventureBookingSystem.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IWeatherService _weatherService;

        public BookingService(
            IUserRepository userRepository,
            IBookingRepository bookingRepository,
            IWeatherService weatherService)
        {
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _weatherService = weatherService;
        }

        public async Task<(bool Success, string Message)> CreateBookingAsync(
            Guid userId, DateTime date, string location)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return (false, "User does not exist");

            var weather = await _weatherService.CheckWeatherAsync(date, location);

            if (!weather.IsGood)
                return (false, $"Booking rejected due to bad weather: {weather.Summary}");

            var booking = new Booking(userId, date, location);
            await _bookingRepository.AddAsync(booking);

            return (true, "Booking confirmed");
        }
    }

}
