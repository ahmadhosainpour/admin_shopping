using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Common.Queries.GetHomePageImages
{
    public class GetHomePageImageService : IGetHomePageImageService
    {

        private readonly IDataBaseContext _context;
        public GetHomePageImageService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<HomePageImageDto>> Execute()
        {
            var images = _context.HomPageImages.OrderByDescending(x => x.Id).ToList().Select(p => new HomePageImageDto
            {
                Id = p.Id,
                Link = p.Link,
                Src = p.Src,
                imageLocation = p.imageLocation
            }).ToList();

            return new ResultDto<List<HomePageImageDto>>()
            {
                Data = images,
                IsSuccess = true

            };
        }
    }
}
