using EndPoint.Site.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Shopping.Application.Interface.Context;
using Shopping.Application.Service.Carts;
using Shopping.Domain.Entities.Carts;
namespace EndPoint.Site.ViewComponents
{
    public class Cart : ViewComponent
    {
        private readonly ICartService _cartService;
        private readonly IDataBaseContext _context;
        private readonly CookiesManager _cookiesManager;    
        public Cart(ICartService cartService, IDataBaseContext context)
        {
            _cartService = cartService;
            _cookiesManager = new CookiesManager(); 
            _context = context; 
        }
        public IViewComponentResult Invoke()
        {
            var userId = ClaimUtility.GetUserId(HttpContext.User);
            var myCart = _cartService.GetMyCart(_cookiesManager.GetBrowserId(HttpContext), userId).Data;
            //var cart = _context.Carts.Where(c => c.Id == myCart.CartId && c.Finished == true);
            //if (cart.IsNullOrEmpty())
            //{
             

            //    return View(viewName: "Cart", myCart);

               
            //}
            //else
            //{
            //    CartDto cartDto = new CartDto()
            //    {
            //        ProductCount = 0,
            //        SumAmount = 0,
            //        CartId = myCart.CartId,
            //        CartItems = new List<CartItemDto>() // empty list → no prices



            //    };
                return View(viewName: "Cart", myCart);
          //  }

            

        }
    }
}
