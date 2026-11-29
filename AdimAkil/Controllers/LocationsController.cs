using AdimAkil.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AdimAkil.Controllers
{
    public class LocationsController : Controller
    {
        private readonly LocationRepository _locationRepository;

        public LocationsController(LocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public IActionResult Index()
        {
            var list = _locationRepository.GetActive();
            return View(list);
        }
    }
}
