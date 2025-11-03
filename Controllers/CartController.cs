using Microsoft.AspNetCore.Mvc;

namespace EcommerceCheckOut.MVC.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
