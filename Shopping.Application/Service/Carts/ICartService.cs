using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Carts
{
    public interface ICartService
    {
        ResultDto AddToCart(long ProductId, Guid BrowserId,string UserId);
        ResultDto RemoveFromCart(long ProductId, Guid BrowserId);
        ResultDto CartList(long ProductId, Guid BrowserId);
        ResultDto<CartDto> GetMyCart(Guid BrowserId,long? UserId);
        ResultDto Add(long CartItemId);
        ResultDto LowOff(long CartItemId);
             void     ClearCart(long CartId);
        

    }

}
