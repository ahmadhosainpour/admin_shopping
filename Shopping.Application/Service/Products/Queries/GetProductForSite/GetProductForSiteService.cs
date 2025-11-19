using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Common;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Queries.GetProductForSite
{
    public class GetProductForSiteService:IGetProductForSiteService
    {
        private readonly IDataBaseContext _context;
        public GetProductForSiteService(IDataBaseContext context)
        {
                _context = context;
        }

        public ResultDto<ResultProductForSiteDto> Execute(Ordering ordering, string SearchKey, int pageSize, int Page, long? CatId )
        {
            int totalRow = 0;
            var poductQuery = _context.Products
                .Include(p => p.ProductsImages).AsQueryable();
            if (CatId!=null)
            {
                poductQuery = poductQuery.Where(p => p.CategoryId==CatId ||p.Category.ParentCategoryId==CatId).AsQueryable();
            }
            if (!string.IsNullOrEmpty(SearchKey))
            {
                poductQuery = poductQuery.Where(p=>p.Name.Contains(SearchKey)||p.Brand.Contains(SearchKey) ).AsQueryable();
            }

             switch (ordering)
            {
                case Ordering.NotOrder:
                    poductQuery = poductQuery.OrderByDescending(p => p.Id).AsQueryable(); 
                    break;
                case Ordering.MostVisited:
                    poductQuery = poductQuery.OrderByDescending(p => p.ViewCount).AsQueryable();
                    break;
                case Ordering.BestSelling:
                  
                    break;
                case Ordering.MostPopular:
                 
                    break;
                case Ordering.theNewest:
                    poductQuery = poductQuery.OrderByDescending(p => p.Id).AsQueryable();
                    break;
                case Ordering.Cheapest:
                    poductQuery = poductQuery.OrderBy(p => p.price ).AsQueryable();
                    break;
                case Ordering.theMostExpensive:
                    poductQuery = poductQuery.OrderByDescending(p => p.price).AsQueryable();
                    break;
                default:
                    break;
            }


            var product= poductQuery.ToPaged(Page, pageSize, out totalRow);//by   out can   transfer parameter to out of method
            Random rd = new Random();
            return new ResultDto<ResultProductForSiteDto>
            {
                Data = new ResultProductForSiteDto
                {
                    TotalRow = totalRow,
                    Products = poductQuery.Select(p => new ProductForSiteDto
                    {
                        Id = p.Id,
                        Star = rd.Next(1, 5),
                        Title = p.Name,
                        ImageSrc = p.ProductsImages.FirstOrDefault().Src,
                        Price = p.price
                    }).ToList(),
                },
                IsSuccess = true,
            };
        }

        public object Execute(string searchKey, int pageSize, int page, long? catId)
        {
            throw new NotImplementedException();
        }
    }
}
