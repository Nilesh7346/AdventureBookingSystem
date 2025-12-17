using Domain.Models;
using Infrastructure.Entities;
using Infrastructure.Repositories.Interfaces;

namespace Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AdventureDbContext _context;

        public BookingRepository(AdventureDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Booking booking)
        {
            var entity = new BookingEntity
            {
                Id = booking.Id,
                UserId = booking.UserId,
                AdventureDate = booking.AdventureDate,
                Location = booking.Location
            };

            _context.Bookings.Add(entity);
            await _context.SaveChangesAsync();
        }
    }

}
