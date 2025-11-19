using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Service.HomePages.AddHomePageImages;
using Shopping.Domain.Entities.HomePages;
using static Shopping.Domain.Entities.HomePages.HomPageImages;

namespace EndPoint.Site.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomePageImagesController : Controller
    {
   private readonly  IAddHomePageImagesservice _addHomePageImagesservice;


        public HomePageImagesController(IAddHomePageImagesservice addHomePageImagesservice)
        {
            _addHomePageImagesservice = addHomePageImagesservice;
        }
        public IActionResult Index()
        {
          

            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost] 
        public IActionResult Add(IFormFile file,string link,ImageLocation imageLocation)
        {

            _addHomePageImagesservice.Execute(new requestAddHomePageImagesDto
            {
                file = file,    
                link = link,
                imageLocation = imageLocation
            });
            return View();
        }
    }
}
