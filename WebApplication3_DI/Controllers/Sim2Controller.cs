using Microsoft.AspNetCore.Mvc;
using WebApplication3_DI.Models.SimModals;

namespace WebApplication3_DI.Controllers
{
    public class Sim2Controller : Controller
    {
        private readonly ISim _ISim;

        public Sim2Controller(ISim isim)
        {
            _ISim = isim;
        }
        public IActionResult Index()
        {
            ViewBag.SimMessage = _ISim.InsertSim();
            return View();
        }
    }
}
