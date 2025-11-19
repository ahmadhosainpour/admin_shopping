using Shopping.Common.Dto;
using Shopping.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Order.Query.GetUserOrders
{
    public interface IGetUserOrdersService
    {
        ResultDto<List<GetUserOrderDto>> Execute(long UserId);
    }

}
