using EndPoint.Site.Utilities;
using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Service.Carts;
using System.Security.Claims;

namespace EndPoint.Site.Controllers
{
    public class CartController : Controller
    {

        private readonly ICartService _cartService;
        private readonly CookiesManager cookiesManager;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
            cookiesManager = new CookiesManager();
        }
        public IActionResult Index()
        {

            var userId = ClaimUtility.GetUserId(User);
            var result = _cartService.GetMyCart(cookiesManager.GetBrowserId(HttpContext),userId);

            return View(result.Data);
        }

        public IActionResult AddToCart(long ProductId)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.Identity?.Name;

            // Check if logged in
            bool isAuthenticated = User.Identity?.IsAuthenticated ?? false;

            _cartService.AddToCart(ProductId, cookiesManager.GetBrowserId(HttpContext), userId);
            return RedirectToAction("Index");
        }

        public IActionResult Add(long CartItemId)
        {
            _cartService.Add(CartItemId);
            return RedirectToAction("Index");
        }

        public IActionResult LowOff(long CartItemId)
        {
            _cartService.LowOff(CartItemId);
            return RedirectToAction("Index");
        }
        public IActionResult Remove(long ProductId)
        {

       
           
            _cartService.RemoveFromCart(ProductId, cookiesManager.GetBrowserId(HttpContext));
            return RedirectToAction("Index");
        }


        

    }
}
