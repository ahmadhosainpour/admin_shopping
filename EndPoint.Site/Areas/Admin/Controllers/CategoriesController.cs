using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Interface.FacadePattern;

namespace EndPoint.Site.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private readonly IFacadePattern _facadePattern;


        public CategoriesController(IFacadePattern facadePattern)
        {
            
            _facadePattern = facadePattern;
        }
        public IActionResult Index(long? ParentId)
        {
            return View(_facadePattern.GetCategoriesService.Execute(ParentId).Data);
        }
        [HttpGet]
        public IActionResult AddNewCategory(long? parentId)
        {
            ViewBag.ParentId = parentId;
            return View();
        }
        [HttpPost]
        public IActionResult AddNewCategory(long? parentId, string Name)
        {
            var result = _facadePattern.AddNewCategoryService.Execute(parentId, Name);
            return Json(result);
        }

    }
}
