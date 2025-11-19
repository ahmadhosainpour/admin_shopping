namespace Shopping.Application.Service.Order.Query.GetUserOrders
{
    public class OrderDetailDto
    {
        public long OrderDetailId { get; set; }
        public string ProductName { get; set; }
        public long ProductId { get; set; }
        public int Price { get; set; }
        public int Count { get; set; }
    }

}
