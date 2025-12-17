
namespace Domain.Models
{
    public class Booking
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public DateTime AdventureDate { get; private set; }
        public string Location { get; private set; }

        public Booking(Guid userId, DateTime date, string location)
        {
            UserId = userId;
            AdventureDate = date;
            Location = location;
        }
    }
}
