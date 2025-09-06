using Microsoft.AspNetCore.Mvc;
using F1DriversApp.Models;
using F1DriversApp.Services;

namespace F1DriversApp.Controllers
{
    public class DriversController : Controller
    {
        private readonly F1Service _service;

        public DriversController(F1Service service)
        {
            _service = service;
        }

        // Lista de conductores con paginación
        public async Task<IActionResult> Index(int page = 1, int limit = 10)
        {
            int offset = (page - 1) * limit;
            var list = await _service.GetDriversAsync(offset, limit);

            ViewBag.Page = page;
            ViewBag.Limit = limit;
            ViewBag.Total = 30; // según tu JSON, total de drivers

            return View(list);
        }

        // Detalles de un conductor
        public async Task<IActionResult> Details(string id)
        {
            var driver = await _service.GetDriverDetailAsync(id);
            if (driver == null) return NotFound();
            return View(driver);
        }
    }
}
