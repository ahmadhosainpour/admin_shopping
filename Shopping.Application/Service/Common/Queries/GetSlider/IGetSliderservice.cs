using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Common.Queries.GetSlider
{
    public interface IGetSliderservice
    {
        ResultDto<List<SliderDto>> Execute();
    }
}
