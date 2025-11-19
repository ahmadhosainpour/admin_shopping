using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Queries.GetProductForAdmin
{
    public class PoductsForAdminDto
    {
        public int RowCount {  get; set; }  
        public int CurrentPage { get; set; }    
        public int PageSize { get; set; } 
        public List<ProductForAdminList_Dto> Products { get; set; }
    }
}
