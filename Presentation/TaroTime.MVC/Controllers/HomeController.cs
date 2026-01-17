using Microsoft.AspNetCore.Mvc;


namespace TaroTime.MVC.Controllers
{
    public class HomeController : Controller
    {
       public async Task <IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> Index1()
        {
            return View();
        }
    }
}
