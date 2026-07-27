using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Tours;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToursController : ControllerBase
    {
        private readonly ITourService _tourService;

        public ToursController(ITourService tourService)
        {
            _tourService = tourService;
        }

        [HttpPost]
        public IActionResult CreateTour(CreateTourRequest request)
        {
            var tour = _tourService.CreateTour(request);

            return Ok(new { tour.Id, tour.Code, tour.Title });
        }
    }
}
