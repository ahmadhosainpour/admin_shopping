using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Shopping.Application.Interface.Context;
using Shopping.Application.Interface.FacadePattern;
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
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.FacadPattern
{
    public class FacadePattern : IFacadePattern
    {
        private readonly IDataBaseContext _Context;
        private IGetProductForAdminService _getProductForAdminService;
        private IGetProductDetailForAdminService _getProductDetailForAdminService;
        private AddNewProductService _addNewProductService;
        private AddNewCategoryService _addNewCategory;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        private IGetAllCategoriesService _getAllCategoriesService;
        private IGetCategoriesService _getCategoriesService;


        private IGetProductForSiteService _getProductForSiteService;

        private IGetProductDetailForSiteService _getProductDetailForSiteService;

        public FacadePattern(IDataBaseContext Context)
        {
            _Context = Context;

        }

        public AddNewCategoryService AddNewCategoryService
        {
            get
            {
                return _addNewCategory = _addNewCategory ?? new AddNewCategoryService(_Context);
            }
        }


        
        public IGetCategoriesService GetCategoriesService
        {
            get
            {
                return _getCategoriesService = _getCategoriesService ?? new GetCategoriesService(_Context);
            }
        }


        public AddNewProductService AddNewProductService
        {
            get
            {
                return _addNewProductService = _addNewProductService ?? new AddNewProductService(_Context, _environment);
            }
        }


        public IGetAllCategoriesService GetAllCategoriesService
        {
            get
            {
                return _getAllCategoriesService = _getAllCategoriesService ?? new GetAllCategoriesService(_Context);
            }
        }



        public IGetProductForAdminService GetProductForAdminService
        {
            get
            {
                return _getProductForAdminService = _getProductForAdminService ?? new GetProductForAdminService(_Context);
            }
        }


  
        public IGetProductDetailForAdminService GetProductDetailForAdminService
        {
            get
            {
                return _getProductDetailForAdminService = _getProductDetailForAdminService ?? new GetProductDetailForAdminServicecs(_Context);
            }
        }

        IAddNewProductService IFacadePattern.AddNewProductService => AddNewProductService;



        public IGetProductForSiteService GetProductForSiteService
        {
            get
            {
                return _getProductForSiteService = _getProductForSiteService ?? new GetProductForSiteService(_Context);
            }
        }


        public IGetProductDetailForSiteService GetProductDetailForSiteService
        {
            get
            {
                return _getProductDetailForSiteService = _getProductDetailForSiteService ?? new GetProductDetailForSiteService(_Context);
            }
        }
    }
}


