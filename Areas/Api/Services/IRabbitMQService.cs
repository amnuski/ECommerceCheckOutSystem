namespace EcommerceCheckOut.MVC.Services
{
    public interface IRabbitMQService
    {
        void PublishOrderMessage(object message, string queueName);
    }
}
