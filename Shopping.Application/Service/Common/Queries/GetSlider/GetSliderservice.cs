using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Common.Queries.GetSlider
{
    public class GetSliderservice : IGetSliderservice
    {
        private readonly IDataBaseContext _context;
        public GetSliderservice(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<SliderDto>> Execute()
         {
            var sliders=_context.Sliders.OrderByDescending(p=>p.Id).ToList().Select(p=>new SliderDto 
            {
                 Link = p.Link,
                 Src = p.Src,
            }).ToList();
            return new ResultDto<List<SliderDto>>()
            {
                Data = sliders,
                IsSuccess = true
            };
            
        }

   
    }
}
