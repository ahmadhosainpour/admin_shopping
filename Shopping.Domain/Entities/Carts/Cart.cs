using Shopping.Domain.Entities.Commons;
using Shopping.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.Carts
{
    public class Cart:BaseEntity
    {
        public User User { get; set; }
        public long UserId { get; set; }

        public Guid BrowserId { get; set; }
        public bool  Finished { get; set; }
        public ICollection<CartItem> cartItems { get; set; }
    }
}
 