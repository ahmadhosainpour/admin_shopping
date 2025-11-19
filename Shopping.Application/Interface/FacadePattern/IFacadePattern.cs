using Shopping.Application.Interface.Context;
using Shopping.Application.Service.Products.Commands.AddNewCategory;
using Shopping.Application.Service.Products.Commands.AddNewProduct;
using Shopping.Application.Service.Products.Queries.GetAllCateGories;
using Shopping.Application.Service.Products.Queries.GetCategories;
using Shopping.Application.Service.Products.Queries.GetProductDetailForAdmin;
using Shopping.Application.Service.Products.Queries.GetProductDetailForSite;
using Shopping.Application.Service.Products.Queries.GetProductForAdmin;
using Shopping.Application.Service.Products.Queries.GetProductForSite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Interface.FacadePattern
{
    public interface IFacadePattern
    {
        IGetProductForAdminService GetProductForAdminService {  get; }
        IGetProductDetailForAdminService GetProductDetailForAdminService { get; }
        IGetAllCategoriesService GetAllCategoriesService {  get; }
        IAddNewProductService AddNewProductService { get; }
        IGetCategoriesService GetCategoriesService { get; }
        AddNewCategoryService AddNewCategoryService { get; }
        IGetProductForSiteService GetProductForSiteService { get; }
        IGetProductDetailForSiteService GetProductDetailForSiteService { get; }
    }
}
