using Domain.Models;

namespace Infrastructure.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking);
    }
}
