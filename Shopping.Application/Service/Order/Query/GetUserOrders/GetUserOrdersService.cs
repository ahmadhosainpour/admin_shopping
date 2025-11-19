using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;

namespace Shopping.Application.Service.Order.Query.GetUserOrders
{
    public class GetUserOrdersService : IGetUserOrdersService
    {
        private readonly IDataBaseContext _context;
        public GetUserOrdersService(IDataBaseContext context)
        {
            _context = context;

        }
        public ResultDto<List<GetUserOrderDto>> Execute(long UserId)
        {
            var orders = _context.orders
                .Include(p => p.OrderDetail).ThenInclude(p => p.Product)
                .Where(o => o.UserId == UserId)
                .OrderByDescending(p => p.Id).ToList().Select(p => new GetUserOrderDto
                {
                    OrderId = p.Id,
                    orderState=p.orderState,
                    RequestPayId = p.RequestPayId,
                    OrderDetails=p.OrderDetail.Select(o=>new OrderDetailDto 
                    {
                         Count=o.count,
                         OrderDetailId=o.Id,
                         Price=o.price,
                         ProductId=o.productId,
                          ProductName=o.Product.Name
                    }).ToList() 
                }).ToList();
            ;
            return new ResultDto<List<GetUserOrderDto>> ()
            {
                IsSuccess = true,
                Data = orders


            };


        }
    }

}
