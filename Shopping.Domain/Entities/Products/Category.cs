using Shopping.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.Products
{
    public class Category : BaseEntity
    {

        public string  Name { get; set; }
        public virtual Category ParentCategory { get; set; }
        public long? ParentCategoryId { get; set; }
        public virtual ICollection<Category> subCategories { get; set; }
        public virtual ICollection<Product> Products { get; set; }   // ✅ Add this
    }
}
