using Shopping.Application.Service.Common.Queries.GetHomePageImages;
using Shopping.Application.Service.Common.Queries.GetSlider;
using Shopping.Application.Service.Products.FacadPattern;
using Shopping.Application.Service.Products.Queries.GetProductForSite;

namespace EndPoint.Site.Models.ViewModels.HomePage
{
    public class HomePageViewModel
    {

        public List<SliderDto> sliders { get; set; }
        public List<HomePageImageDto> PageImages{ get; set; }
        public List<ProductForSiteDto> Camera { get; set; }
    }
}
