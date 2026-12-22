using AdimAkil.Repositories;
using AdimAkil.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class LocationsController : Controller
    {
        private readonly LocationRepository _locationRepository;
        private readonly IMapper _mapper;

        public LocationsController(LocationRepository locationRepository, IMapper mapper)
        {
            _locationRepository = locationRepository;
            _mapper = mapper;
        }

        public IActionResult Index(string? city)
        {
            var locations = _mapper.Map<List<LocationViewModel>>(_locationRepository.GetActiveWithCars());
            var model = new LocationListViewModel
            {
                Locations = locations,
                Cities = locations.GroupBy(l => l.City)
                    .Select(g => (City: g.Key, Count: g.Count()))
                    .OrderByDescending(x => x.Count).ThenBy(x => x.City).ToList(),
                City = city
            };
            return View(model);
        }
    }
}
