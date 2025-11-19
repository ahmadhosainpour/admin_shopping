using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Common.Queries.GetMenuItem
{


    public class GetMenuItemService:IGetMenuItemService
    {
        private readonly IDataBaseContext _context;
        public GetMenuItemService(IDataBaseContext context)
        {
                _context = context;
        }

        public ResultDto<List<MenuItemDto>> Execute()
        {
            var category = _context.Categories.Where(p=>p.ParentCategoryId==null).Include(p => p.subCategories).ToList().Select(p => new MenuItemDto()
            {
                CatId = p.Id,
                Name = p.Name,
                Child = p.subCategories.ToList().Select(child => new MenuItemDto
                { 
                  CatId=child.Id,
                  Name=child.Name,  
                }).ToList(),    

            }).ToList();

            return new ResultDto<List<MenuItemDto>>()
            {
                Data=category,
                IsSuccess=true,
            };
        }
    }
}
