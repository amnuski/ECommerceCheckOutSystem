using Microsoft.AspNetCore.Mvc;

namespace EcommerceCheckOut.MVC.Controllers
{
    public class MyOrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
