using Shopping.Domain.Entities.Commons;
using Shopping.Domain.Entities.Finance;
using Shopping.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.Orders
{
    public class Order:BaseEntity
    {
        public virtual User user { get; set; }
        public long UserId{ get; set; }
        public virtual RequestPay RequestPay { get; set; }
        public long RequestPayId { get; set; }
        public OrderState  orderState { get; set; }
        public string Address { get; set; }
        public virtual ICollection<OrderDetail>  OrderDetail { get; set; }//  do not need to migration because it is in app 
    }


}
