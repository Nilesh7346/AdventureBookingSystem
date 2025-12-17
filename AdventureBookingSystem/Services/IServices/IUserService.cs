namespace AdventureBookingSystem.Services.IServices
{
    public interface IUserService
    {
        Task<Guid> RegisterAsync(string name, string email);
    }
}
