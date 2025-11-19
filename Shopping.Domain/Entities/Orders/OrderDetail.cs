using Shopping.Domain.Entities.Commons;
using Shopping.Domain.Entities.Products;

namespace Shopping.Domain.Entities.Orders
{
    public class OrderDetail :BaseEntity
    {
        public virtual Order Order { get; set; }
        public long orderId { get; set; }
        public virtual Product Product { get; set; }
        public long productId { get; set; }
        public int price { get; set; }
        public int count { get; set; }


    }


}
