using Microsoft.AspNetCore.Mvc;
using WebApplication3_DI.Models.SimModals;

namespace WebApplication3_DI.Controllers
{
    public class SimController : Controller
    {
        private readonly ISim _ISim;
        public SimController(ISim iSim)
        {
            _ISim = iSim;
        }
        public IActionResult Index()
        {
            ViewBag.SimMessage = _ISim.InsertSim();
            return View();
        }
    }
}
