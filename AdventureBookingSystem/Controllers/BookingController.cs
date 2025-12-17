using AdventureBookingSystem.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace AdventureBookingSystem.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingRequest request)
        {
            var result = await _bookingService.CreateBookingAsync(
                request.UserId, request.Date, request.Location);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }

}
