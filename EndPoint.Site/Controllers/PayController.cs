using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shopping.Application.Service.Carts;
using Shopping.Application.Service.Finance.Command.AddREquestPay;
using Shopping.Application.Services.Fainances.Queries.GetRequestPayService;
using EndPoint.Site.Utilities;
using Shopping.Application.Service.Order.Commands.AddNewOrder;
using Shopping.Application.Interface.Context;
using EndPoint.Site.ViewComponents;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Cors.Infrastructure;


namespace EndPoint.Site.Controllers
{
    [Authorize]
    public class PayController : Controller
    {
        private readonly IAddRequestPayService _addRequestPayService;
        private readonly ICartService _cartService;
        private readonly CookiesManager _cookiesManeger;
        private readonly IGetRequestPayService _getRequestPayService;
        private readonly IAddNewOrderService _addNewOrderService;
        private readonly IDataBaseContext _context;





        // Example Sandbox Merchant ID (replace with your own sandbox account later)
        private const string MerchantId = "12345678-1234-1234-1234-123456789abc";

        public PayController(
            IAddRequestPayService addRequestPayService,
            ICartService cartService,
            IGetRequestPayService getRequestPayService, 
            IAddNewOrderService addNewOrderService,
            IDataBaseContext context
         )
        {
            _addRequestPayService = addRequestPayService;
            _cartService = cartService;
            _cookiesManeger = new CookiesManager();
            _getRequestPayService = getRequestPayService;
            _addNewOrderService = addNewOrderService;
            _context = context;
         
          
        }

        // Request payment
        public async Task<IActionResult> Index()
        {
            long? userId = ClaimUtility.GetUserId(User);
            var cart = _cartService.GetMyCart(_cookiesManeger.GetBrowserId(HttpContext), userId);

            if (cart.Data.ProductCount <= 0)
                return RedirectToAction("Index", "Cart");

            var requestPay = _addRequestPayService.Execute(cart.Data.SumAmount, userId.Value);
            long amountToPay = requestPay.Data.Amount;
            if (amountToPay < 1000)
                amountToPay = 1000; // Minimum allowed
            var payload = new
            {
                merchant_id = MerchantId,
                amount = requestPay.Data.Amount,
                callback_url = $"https://localhost:7013/Pay/Verify?guid={requestPay.Data.guid}",
                description = $"پرداخت فاکتور شماره: {requestPay.Data.RequestPayId}",
                email = requestPay.Data.Email,
                mobile = "09121112222"
            };

            using var client = new HttpClient();
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://sandbox.zarinpal.com/pg/v4/payment/request.json", content);

            var raw = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ZarinpalPaymentResult>(raw);

            if (result?.data?.authority != null)
                return Redirect($"https://sandbox.zarinpal.com/pg/StartPay/{result.data.authority}");

            return Content($"خطا در ارتباط با درگاه پرداخت: {raw}");
        }

        // Verify payment
        public async Task<IActionResult> Verify(Guid guid, string authority, string status)
        {
            var requestPay = _getRequestPayService.Execute(guid);

            var payload = new
            {
                merchant_id = MerchantId,
                amount = requestPay.Data.Amount,
                authority = authority
            };

            using var client = new HttpClient();
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://sandbox.zarinpal.com/pg/v4/payment/verify.json", content);
            var userId = ClaimUtility.GetUserId(HttpContext.User);
            var raw = await response.Content.ReadAsStringAsync();
            var verificationResult = JsonConvert.DeserializeObject<ZarinpalVerificationResult>(raw);
            long? UserId = ClaimUtility.GetUserId(User);
            var cart = _cartService.GetMyCart(_cookiesManeger.GetBrowserId(HttpContext),UserId);
            if (verificationResult?.data?.code == 100) 
            {
                _addNewOrderService.Execute(new RequestAddNewOrderServiceDto() 
                {
                     CartId=cart.Data.CartId,
                     UserId=UserId.Value,
                    RequestPayId=requestPay.Data.Id,
                });
   
       _cartService.ClearCart(cart.Data.CartId);



                return RedirectToAction("Index", "Orders");
            }
               

            return Content($"پرداخت ناموفق: {raw}");
       
        }
    }
}
