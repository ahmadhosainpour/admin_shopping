using Shopping.Domain.Entities.HomePages;

namespace Shopping.Application.Service.Common.Queries.GetHomePageImages
{
    public class HomePageImageDto
    {
        public long Id { get; set; }
        public string  Src { get; set; }
        public string Link { get; set; }
        public ImageLocation imageLocation { get; set; }
    }
}
