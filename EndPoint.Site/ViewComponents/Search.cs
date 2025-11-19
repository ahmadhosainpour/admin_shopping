using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Service.Common.Queries.GetCategory;
using Shopping.Application.Service.Common.Queries.GetMenuItem;

namespace EndPoint.Site.ViewComponents
{
    public class Search: ViewComponent
    {
        private readonly IGetCategoryService _getCategoryService;

        public Search(IGetCategoryService getCategoryService)
        {
            _getCategoryService = getCategoryService;
        }
 


        public IViewComponentResult Invoke()
        {
            var menuItem = _getCategoryService.Execute();
            return View(viewName: "Search", menuItem.Data);
        }

    }
}  

