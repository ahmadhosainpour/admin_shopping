using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Interface.FacadePattern;
using Shopping.Application.Service.Products.Queries.GetProductForSite;

namespace EndPoint.Site.Controllers
{
    public class ProductController : Controller
    {
        private readonly IFacadePattern _productFacad;

        public ProductController(IFacadePattern productFacad)
        {
            _productFacad = productFacad;
        }
        public IActionResult Index(Ordering ordering,string SearchKey, long? CatId=null,int page = 1,int pageSize=20)
        {
            return View(_productFacad.GetProductForSiteService.Execute(ordering, SearchKey, pageSize, page, CatId).Data);
        }

         
        public IActionResult Detail(long Id)
        {
            return View(_productFacad.GetProductDetailForSiteService.Execute(Id).Data);
        }
    }
}
