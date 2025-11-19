using Microsoft.AspNetCore.Http;
using Shopping.Domain.Entities.HomePages;
using static Shopping.Domain.Entities.HomePages.HomPageImages;

namespace Shopping.Application.Service.HomePages.AddHomePageImages
{
    public class requestAddHomePageImagesDto 
    {
        public IFormFile file { get; set; }
        public string link { get; set; }
        public ImageLocation imageLocation { get; set; }
    }
}
