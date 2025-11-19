using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Service.HomePages.AddNewSlider;

namespace EndPoint.Site.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlidersController : Controller
    {
      private readonly IAddNewSliderService _sliderService;
        public SlidersController(IAddNewSliderService sliderService)
        {
            _sliderService = sliderService;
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
        public IActionResult Add(IFormFile file,string link)
        {
            _sliderService.Execute(file,link);
            return View();
        }
    }
}
 