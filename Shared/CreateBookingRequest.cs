namespace Shared
{
    public record CreateBookingRequest(Guid UserId, DateTime Date, string Location);
}
