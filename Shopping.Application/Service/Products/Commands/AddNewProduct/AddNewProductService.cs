using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Commands.AddNewProduct
{
  
    public class AddNewProductService:IAddNewProductService
    {
        private readonly IDataBaseContext _context;
        private readonly IHostingEnvironment _environment;

        public AddNewProductService(IDataBaseContext context, IHostingEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public ResultDto Execute(RequestAddNewProductDto request)
        {
            try
            {
                var category = _context.Categories.Find(request.CategoryId);
                Product product = new Product()
                {
                    Brand = request.Brand,
                    Description = request.Description,
                    Name = request.Name,
                    price = request.Price,
                    Inventory = request.Inventory,
                    Category = category,
                    Displayed = request.displayed,
                };
                _context.Products.Add(product);
                List<ProductImages>productImages = new List<ProductImages>();
                foreach (var item  in request.Images)
                {
                    var uploadResult=UploadFile(item);  
                    productImages.Add(new ProductImages 
                    {
                        Product=product,
                        Src=uploadResult.FileNameAddress,
                    });
                }
                _context.ProductImages.AddRange(productImages);//اضافه کردن یک لیست 
                List<ProductFeatures> productFeatures = new List<ProductFeatures>();
                foreach (var item in request.Features)
                {
                    productFeatures.Add(new ProductFeatures 
                    {
                        DisplayName = item.DisplayName,
                       Value = item.Value,
                       Product=product,
                    });
                }
                _context.ProductFeatures.AddRange(productFeatures);

                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "محصول با موفقیت به محصولات فروشگاه اضافه شد",
                };
            }
            catch (Exception ex)
            {

                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "خطا رخ داد ",
                };
            }
        }

        private UploadDto UploadFile(IFormFile file)
        {
            if (file != null)
            {
                string folder = $@"images\ProductImages\";

                string webRoot = _environment?.WebRootPath;
                if (string.IsNullOrEmpty(webRoot))
                {
                    webRoot = Path.Combine(_environment?.ContentRootPath ?? Directory.GetCurrentDirectory(), "wwwroot");
                }

                var uploadsRootFolder = Path.Combine(webRoot, folder);
                if (!Directory.Exists(uploadsRootFolder))
                {
                    Directory.CreateDirectory(uploadsRootFolder);
                }


                if (file == null || file.Length == 0)
                {
                    return new UploadDto()
                    {
                        status = false,
                        FileNameAddress = "",
                    };
                }

                string fileName = DateTime.Now.Ticks.ToString() + file.FileName;
                var filePath = Path.Combine(uploadsRootFolder, fileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                return new UploadDto()
                {
                    FileNameAddress = folder + fileName,
                    status = true,
                };
            }
            else
            {
                return new UploadDto { status = false, FileNameAddress = "" };
            }
                return null;
        }
    }
}
