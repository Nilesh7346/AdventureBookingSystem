namespace AdventureBookingSystem.Services.IServices
{
    public interface IBookingService
    {
        Task<(bool Success, string Message)> CreateBookingAsync(Guid userId, DateTime date, string location);
    }
}
