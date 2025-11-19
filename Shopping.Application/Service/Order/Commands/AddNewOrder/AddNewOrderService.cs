using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shopping.Domain.Entities.Orders;

namespace Shopping.Application.Service.Order.Commands.AddNewOrder
{
    public class AddNewOrderService : IAddNewOrderService
    {
        private readonly IDataBaseContext _context;

        public AddNewOrderService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto Execute(RequestAddNewOrderServiceDto request)
        {
            var user = _context.Users.Find(request.UserId);
            var requestpay = _context.RequestPays.Find(request.RequestPayId);
            var cart = _context.Carts.Include(p => p.cartItems).ThenInclude(p=>p.Product).Where(p => p.Id == request.CartId).FirstOrDefault();//برای دسترسی به propertyهای cart

            requestpay.IsPay = true;
            requestpay.PayDate = DateTime.Now;
            cart.Finished = true;
            Shopping.Domain.Entities.Orders.Order order = new Shopping.Domain.Entities.Orders.Order()
            {
                Address = "",
                orderState = OrderState.Proccessing,
                RequestPay = requestpay,
                user = user,


            };
            _context.orders.Add(order);
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            foreach (var item in cart.cartItems)
            {
                OrderDetail orderDetail = new OrderDetail
                {
                    count=item.Count,   
                    Order=order,
                    price=item.Product.price,
                    Product=item.Product,
                };
                orderDetails.Add(orderDetail);
            }


            _context.orderDetails.AddRange(orderDetails);
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "پرداخت با موفقیت انجام شد"
            };




        }
    }
}
