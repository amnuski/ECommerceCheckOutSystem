using Microsoft.AspNetCore.Mvc;

namespace EcommerceCheckOut.MVC.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
