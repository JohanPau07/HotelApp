using HotelApp.BL.Interfaces;
using HotelApp.DAL.Models;
using HotelApp.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HotelApp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHotelService _hotelService;
        private readonly IFloorService _floorService;
        private readonly IRoomService _roomService;

        public HomeController(ILogger<HomeController> logger, IHotelService hotelService,
            IFloorService floorService, IRoomService roomService)
        {
            _logger = logger;
            _hotelService = hotelService;
            _floorService = floorService;
            _roomService = roomService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel();

            var hotels = await _hotelService.GetAllAsync();
            if (!hotels.Success)
            {
                model.Error = hotels.Message;
                return View(model);
            }

            model.Hotels = (hotels.Data as List<Hotel> ?? new List<Hotel>())
                .Where(h => h.IsActive)
                .OrderBy(h => h.Name)
                .ToList();

            var floorHotel = ((await _floorService.GetAllAsync()).Data as List<Floor> ?? new List<Floor>())
                .ToDictionary(f => f.Id, f => f.HotelId);
            var rooms = (await _roomService.GetAllAsync()).Data as List<Room> ?? new List<Room>();

            // Habitaciones activas y que no estén en mantenimiento ni fuera de servicio, por hotel
            model.RoomCounts = rooms
                .Where(r => r.IsActive && r.Status != 4 && r.Status != 5 && floorHotel.ContainsKey(r.FloorId))
                .GroupBy(r => floorHotel[r.FloorId])
                .ToDictionary(g => g.Key, g => g.Count());

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}