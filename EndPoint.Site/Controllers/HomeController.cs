using BootstrapBlazor.Components;
using EndPoint.Site.Models;
using EndPoint.Site.Models.ViewModels.HomePage;
using Microsoft.AspNetCore.Mvc;
using Shopping.Application.Interface.FacadePattern;
using Shopping.Application.Service.Common.Queries.GetHomePageImages;
using Shopping.Application.Service.Common.Queries.GetSlider;
using Shopping.Application.Service.Products.Queries.GetProductForSite;
using System.Diagnostics;
using System.Drawing.Printing;

namespace EndPoint.Site.Controllers
{
    public class HomeController : Controller
    {
       
        private readonly IGetSliderservice _getSliderservice;
        private readonly IGetHomePageImageService _HomePageImageService;
        private readonly IFacadePattern _facadePattern;
        public HomeController(IGetSliderservice getSliderservice,IGetHomePageImageService getHomePageImageService, IFacadePattern facadePattern)
        {
           _getSliderservice = getSliderservice;
            _HomePageImageService = getHomePageImageService;
            _facadePattern = facadePattern;
        }

        public IActionResult Index() 
         {
            HomePageViewModel HomePage = new HomePageViewModel()
            {
                sliders = _getSliderservice.Execute().Data,
                PageImages = _HomePageImageService.Execute().Data,
                Camera = _facadePattern.GetProductForSiteService.Execute(Ordering.theNewest, null, 6 , 1 , 2).Data.Products,
            };
            return View(HomePage);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
