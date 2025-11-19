using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Commands.RemoveProduct
{
    public class RemoveProductService : IRemoveProductService
    {
        private readonly IDataBaseContext _context;

        public RemoveProductService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto Execute(long ProductID)
        {
            var product = _context.Products.Find(ProductID);
            if (product==null)
            {
                return new ResultDto() 
                {
                    IsSuccess = false,
                    Message= "محصول یافت نشد"
                };
               

            }
            product.RemoveTime = DateTime.Now;
            product.IsREmoved = true;
            _context.SaveChanges();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "محصول با موفقیت حذف شد "
            };
        }
    }
}
