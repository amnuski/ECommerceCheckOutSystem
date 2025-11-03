using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EcommerceCheckOut.MVC.Data;
using EcommerceCheckOut.MVC.Models;
using EcommerceCheckOut.MVC.Services;

namespace EcommerceCheckOut.MVC.Controllers
{
    [Area("Api")]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPayPalService _payPalService;
        private readonly IOrderService _orderService;
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPayPalService payPalService,
            IOrderService orderService,
            AppDbContext context,
            ILogger<PaymentController> logger)
        {
            _payPalService = payPalService;
            _orderService = orderService;
            _context = context;
            _logger = logger;
        }

        [HttpPost("create/{orderId}")]
        public async Task<ActionResult> CreatePayment(int orderId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null) return NotFound();
            if (order.Status != OrderStatus.Pending) return BadRequest("Order cannot be paid");

            var paypalOrder = await _payPalService.CreateOrderAsync(order.TotalAmount);

            order.PayPalOrderId = paypalOrder.Id;
            order.Status = OrderStatus.Processing;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Payment created for order {OrderNumber}", order.OrderNumber);

            var approveUrl = paypalOrder.Links.FirstOrDefault(l => l.Rel == "approve")?.Href;

            return Ok(new
            {
                orderId = order.Id,
                paypalOrderId = order.PayPalOrderId,
                approveUrl
            });
        }

        [HttpPost("capture/{orderId}")]
        public async Task<ActionResult> CapturePayment(int orderId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null) return NotFound();
            if (string.IsNullOrEmpty(order.PayPalOrderId)) return BadRequest("No PayPal order found");
            
            // Check if already captured
            if (order.Status == OrderStatus.PaymentCompleted)
            {
                return Ok(new { message = "Payment already captured" });
            }

            var captured = await _payPalService.CaptureOrderAsync(order.PayPalOrderId);

            if (captured)
            {
                order.PaymentStatus = "COMPLETED";
                await _orderService.UpdateOrderStatusAsync(orderId, OrderStatus.PaymentCompleted);
                _logger.LogInformation("Payment captured for order {OrderNumber}", order.OrderNumber);
                return Ok(new { message = "Payment successful", orderId = order.Id });
            }

            return BadRequest("Payment capture failed. Make sure the user approved the order via PayPal.");
        }
        
        [HttpGet("success")]
        [AllowAnonymous] 
        public async Task<IActionResult> Success([FromQuery] string token)
        {
            // This handles PayPal redirect after approval
            // Find the order by PayPal token (PayPalOrderId)
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.PayPalOrderId == token);
            
            if (order == null)
            {
                return Redirect($"/Cart?error=Order not found");
            }
            
            // Redirect to the capture endpoint automatically
            return Redirect($"/Checkout?orderId={order.Id}&autoCapture=true");
        }
        
        [HttpGet("cancel")]
        [AllowAnonymous] 
        public IActionResult Cancel()
        {
            return Redirect("/Cart?cancelled=true&message=Payment cancelled");
        }
    }
}

