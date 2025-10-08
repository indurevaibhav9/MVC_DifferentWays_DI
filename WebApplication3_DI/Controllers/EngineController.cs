using Microsoft.AspNetCore.Mvc;
using WebApplication3_DI.Models;

namespace WebApplication3_DI.Controllers
{
    public class EngineController : Controller
    {
        private readonly IEngine _engine;

        public EngineController(IEngine engine)
        {
            _engine = engine;
        }

        public IActionResult Index()
        {
            ViewBag.EngineStartedMessage =  _engine.start();
            return View();
        }
    }
}
