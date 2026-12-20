using Microsoft.AspNetCore.Mvc;

namespace HookHarbor.Controllers
{
    public class DocsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}