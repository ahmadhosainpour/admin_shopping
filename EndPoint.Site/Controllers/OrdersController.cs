using EndPoint.Site.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Service.Order.Query.GetUserOrders;

namespace EndPoint.Site.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {

        private readonly IGetUserOrdersService _GetUserOrdersService;


        public OrdersController(IGetUserOrdersService GetUserOrdersService)
        {
            _GetUserOrdersService = GetUserOrdersService;
        }
        public IActionResult Index()
        {

            long UserId = ClaimUtility.GetUserId(User).Value;
            var orders = _GetUserOrdersService.Execute(UserId).Data;

            return View(orders);
        }
    }
}
