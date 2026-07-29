using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Services.Models.Requests.Tours;
using TourAgency.Services.Models.Responses.Tours;

namespace TourAgency.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrator,TravelAgent")]
    public class ToursController : ControllerBase
    {
        private readonly ITourService _tourService;

        public ToursController(ITourService tourService)
        {
            _tourService = tourService;
        }

        [HttpPost]
        public ActionResult<TourResponse> CreateTour(CreateTourRequest request)
        {
            var tour = _tourService.CreateTour(request);

            return Ok(new TourResponse { Id = tour.Id, Code = tour.Code, Title = tour.Title });
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult<IEnumerable<TourSummaryResponse>> GetActiveTours()
        {
            var tours = _tourService.GetActiveTours();


            return Ok(tours.Select(t => new TourSummaryResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                Price = t.Price,
                Stops = t.TourDetails
                    .OrderBy(td => td.Sequence)
                    .Select(td => new TourStopResponse
                    {
                        Days = td.Days,
                        Sequence = td.Sequence,
                        CityName = td.City.Name,
                        CountryName = td.City.Country.Name,
                        HotelName = td.Hotel?.Name
                    })
                    .ToList()
            }));
        }
    }
}
