using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Shopping.Application.Interface.FacadePattern;
using Shopping.Application.Service.Products.Commands.AddNewProduct;
using Shopping.Application.Service.Products.Commands.RemoveProduct;

namespace EndPoint.Site.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {

        private readonly IFacadePattern _FacadePattern;
        private readonly IRemoveProductService _RemoveProductService;
        public ProductsController(IFacadePattern FacadePattern, IRemoveProductService RemoveProductService)
        {
            _FacadePattern = FacadePattern;
            _RemoveProductService = RemoveProductService;
        }
        [HttpGet]
        public IActionResult Index(int Page = 1, int PageSize = 20)
        {
            Response.Cookies.Append("Message", "wellcome  to asp.net", new CookieOptions
            {
                HttpOnly = false,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Path = Request.PathBase.HasValue ? Request.PathBase.ToString() : "/",
                Expires=DateTime.Now.AddMinutes(2)
            });
            return View(_FacadePattern.GetProductForAdminService.Execute(Page,PageSize).Data);
        }


        public IActionResult ReadCookie()
        {

            string cookieValue;
            if (Request.Cookies.TryGetValue("Message",out cookieValue))
            {
                var cookievalue = Request.Cookies["Message"].ToString();
            }
            else
            {
                cookieValue = "کوکی یافت نشد";
            }
            return Ok(cookieValue);
        }


        public IActionResult   RemoveCookie()
        {
            Response.Cookies.Delete("Message");

          return Ok("remove cookie");    
       
        }

        [HttpGet]
        public IActionResult AddNewProduct()
        {
            ViewBag.Categories = new SelectList(_FacadePattern.GetAllCategoriesService.Execute().Data, "Id", "Name");

            return View();  
        }
        [HttpPost]
        public IActionResult AddNewProduct(RequestAddNewProductDto request, List<AddNewProduct_Features> Feature)
        {
            List<IFormFile> images= new List<IFormFile>();
            for (int i = 0; i < Request.Form.Files.Count; i++)

            {
                var file = Request.Form.Files[i];
                images.Add(file);
            }
            request.Images = images;
            request.Features = Feature;
            return Json(_FacadePattern.AddNewProductService.Execute(request));

         
        }

        public IActionResult Detail(long Id) 
        {
            return View(_FacadePattern.GetProductDetailForAdminService.Execute(Id).Data);
        }

        [HttpPost]
        public IActionResult Delete(long Id)
        {
            return Json(_RemoveProductService.Execute(Id));
        }
    }
}
