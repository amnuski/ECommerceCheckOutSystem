using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;
using PayPalHttp;
using Microsoft.Extensions.Logging;
using DotNetEnv;

namespace EcommerceCheckOut.MVC.Services;

public interface IPayPalService
{
    Task<Order> CreateOrderAsync(decimal amount, string currency = "USD");
    Task<bool> CaptureOrderAsync(string orderId);
}

public class PayPalService : IPayPalService
{
    private readonly PayPalHttpClient _client;
    private readonly ILogger<PayPalService> _logger;

    public PayPalService(ILogger<PayPalService> logger)
    {
        _logger = logger;

        // Load .env file (local development)
        Env.Load();

        // Read secrets safely using fully qualified System.Environment
        var clientId = System.Environment.GetEnvironmentVariable("PAYPAL_CLIENT_ID");
        var clientSecret = System.Environment.GetEnvironmentVariable("PAYPAL_CLIENT_SECRET");

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            throw new InvalidOperationException("PayPal API credentials are missing. Set them in .env or environment variables.");
        }

        // Initialize PayPal Sandbox environment
        var environment = new SandboxEnvironment(clientId, clientSecret);
        _client = new PayPalHttpClient(environment);
    }

    // Create a PayPal order
    public async Task<Order> CreateOrderAsync(decimal amount, string currency = "USD")
    {
        var orderRequest = new OrderRequest
        {
            CheckoutPaymentIntent = "CAPTURE",
            PurchaseUnits = new List<PurchaseUnitRequest>
            {
                new PurchaseUnitRequest
                {
                    AmountWithBreakdown = new AmountWithBreakdown
                    {
                        CurrencyCode = currency,
                        Value = amount.ToString("F2")
                    }
                }
            },
            ApplicationContext = new ApplicationContext
            {
                ReturnUrl = "http://localhost:5070/api/Payment/success",
                CancelUrl = "http://localhost:5070/api/Payment/cancel"
            }
        };

        var request = new OrdersCreateRequest();
        request.Prefer("return=representation");
        request.RequestBody(orderRequest);

        var response = await _client.Execute(request);
        var result = response.Result<Order>();

        _logger.LogInformation("PayPal order created: {OrderId}", result?.Id);
        return result!;
    }

    // Capture a PayPal order
    public async Task<bool> CaptureOrderAsync(string orderId)
    {
        var request = new OrdersCaptureRequest(orderId);
        request.Prefer("return=representation");
        request.RequestBody(new OrderActionRequest());

        try
        {
            var response = await _client.Execute(request);
            var result = response.Result<Order>();
            var status = result?.Status ?? string.Empty;

            _logger.LogInformation("PayPal order captured: {OrderId}, Status: {Status}", result?.Id, status);
            return status == "COMPLETED";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to capture PayPal order: {OrderId}", orderId);
            return false;
        }
    }
}
