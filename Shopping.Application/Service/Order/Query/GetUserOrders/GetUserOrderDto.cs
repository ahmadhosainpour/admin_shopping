using Shopping.Domain.Entities.Orders;

namespace Shopping.Application.Service.Order.Query.GetUserOrders
{
    public class GetUserOrderDto
    {
        public long OrderId { get; set; }
        public OrderState orderState { get; set; }
        public long RequestPayId { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; }

    }

}
