using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Common;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Queries.GetProductForAdmin
{
 
        public class GetProductForAdminService : IGetProductForAdminService
    {
            private readonly IDataBaseContext _context;
            public GetProductForAdminService(IDataBaseContext context)
            {
                _context = context;
            }

            public ResultDto<PoductsForAdminDto> Execute(int Page = 1, int PageSize = 20)
            {
                int rowCount = 0;
                var products = _context.Products
                    .Include(p => p.Category)
                    .ToPaged(Page, PageSize, out rowCount)
                    .Select(p => new ProductForAdminList_Dto
                    {
                        Id = p.Id,
                        Brand = p.Brand,
                        Category = p.Category.Name,
                        Description = p.Description,
                        Displayed = p.Displayed,
                        Inventory = p.Inventory,
                        Name = p.Name,
                        Price = p.price,
                    }).ToList();

                return new ResultDto<PoductsForAdminDto>()
                {
                    Data = new PoductsForAdminDto()
                    {
                        Products = products,
                        CurrentPage = Page,
                        PageSize = PageSize,
                        RowCount = rowCount
                    },
                    IsSuccess = true,
                    Message = "",
                };
            }
        }
    }

