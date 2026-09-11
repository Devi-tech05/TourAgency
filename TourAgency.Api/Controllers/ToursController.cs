using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourAgency.Services.Interfaces.Services;
using TourAgency.Contracts.Requests.Tours;
using TourAgency.Contracts.Responses.Common;
using TourAgency.Contracts.Responses.Tours;
using Microsoft.AspNetCore.Mvc.RazorPages;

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
        public ActionResult<PagedResult<TourSummaryResponse>> GetActiveTours(int page = 1, int pageSize = 10) =>
            Ok(BuildPagedResult(activeOnly: true, page, pageSize));

        [HttpGet("all")]
        public ActionResult<PagedResult<TourSummaryResponse>> GetAllTours(int page = 1, int pageSize = 10) =>
            Ok(BuildPagedResult(activeOnly: false, page, pageSize));

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<TourSummaryResponse>> GetTourById(int id)
        {
            var tour = await _tourService.GetByIdAsync(id);
            if (tour == null)
            {
                return NotFound();
            }

            var tourDetails = await _tourService.GetTourDetailsAsync(id);

            return Ok(new TourSummaryResponse
            {
                Id = tour.Id,
                Title = tour.Title,
                Description = tour.Description,
                StartDate = tour.StartDate,
                EndDate = tour.EndDate,
                Price = tour.Price,
                IsActive = tour.IsActive,
                Stops = tourDetails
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
            });
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public ActionResult<PagedResult<TourSummaryResponse>> SearchTours([FromQuery] TourSearchRequest request)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var (items, totalCount) = _tourService.SearchToursPaged(
                request.Query, request.Region, request.MaxPrice, request.MinDays, request.MaxDays,
                request.Month, request.MinRating, request.Sort, page, pageSize);

            return Ok(new PagedResult<TourSummaryResponse>
            {
                Items = MapTours(items).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        [HttpPost("{id}/activate")]
        public IActionResult ActivateTour(int id)
        {
            _tourService.ActivateTour(id);
            return NoContent();
        }

        [HttpPost("{id}/deactivate")]
        public IActionResult DeactivateTour(int id)
        {
            _tourService.DeactivateTour(id);
            return NoContent();
        }

        private PagedResult<TourSummaryResponse> BuildPagedResult(bool activeOnly, int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (items, totalCount) = _tourService.GetTours(activeOnly, page, pageSize);

            return new PagedResult<TourSummaryResponse>
            {
                Items = MapTours(items).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private static IEnumerable<TourSummaryResponse> MapTours(IEnumerable<TourAgency.Entities.Entities.Tour> tours) =>
            tours.Select(t => new TourSummaryResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                Price = t.Price,
                IsActive = t.IsActive,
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
            });
    }
}
