using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.HomePages.AddHomePageImages
{
    public interface IAddHomePageImagesservice
    {
        ResultDto Execute(requestAddHomePageImagesDto request);
    }
}
