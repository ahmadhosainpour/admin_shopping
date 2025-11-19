namespace EndPoint.Site.Controllers
{
    // Models for deserializing ZarinPal v4 responses
    public class ZarinpalPaymentResult
    {
        public int code { get; set; }
        public string message { get; set; }
        public ZarinpalPaymentData data { get; set; }
    }
}
