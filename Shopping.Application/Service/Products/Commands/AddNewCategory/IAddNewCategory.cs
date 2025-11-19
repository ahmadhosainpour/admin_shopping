using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Commands.AddNewCategory
{
    public interface IAddNewCategory
    {
        ResultDto Execute(long? ParentId, string Name);
    }
}
