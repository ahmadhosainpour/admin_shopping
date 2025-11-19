using Shopping.Application.Interface.Context;
using Shopping.Application.Service.Carts;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Finance.Command.AddREquestPay
{
    public class AddRequestPayService : IAddRequestPayService
    {

        private readonly IDataBaseContext _context;
 



        public AddRequestPayService(IDataBaseContext context)
        {
            _context = context;
          
                
        }
        public ResultDto<ResultRequestPayDto> Execute(int Amount, long userId)
        {
            var user=_context.Users.Find(userId);
            RequestPay requestPay = new RequestPay()
            {
                Amount = Amount,
                Guid = Guid.NewGuid(),
                IsPay = false,
                user = user
                


            };
            _context.RequestPays.Add(requestPay);
       

            _context.SaveChanges();
            return new ResultDto<ResultRequestPayDto>() 
            {
                Data=new ResultRequestPayDto()
                {
                    guid=requestPay.Guid,
                    Amount=requestPay.Amount
                   

                },
                IsSuccess = true
                
            };
        }
    }


}

