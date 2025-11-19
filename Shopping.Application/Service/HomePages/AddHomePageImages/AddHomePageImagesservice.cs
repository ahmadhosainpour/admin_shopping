using Microsoft.AspNetCore.Http;

using Shopping.Application.Interface.Context;
using Microsoft.AspNetCore.Hosting;
using Shopping.Application.Service.Products.Commands.AddNewProduct;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using Shopping.Domain.Entities.HomePages;

namespace Shopping.Application.Service.HomePages.AddHomePageImages
{
    public class AddHomePageImagesservice : IAddHomePageImagesservice
    {
        private readonly IDataBaseContext _context;
        private readonly IHostingEnvironment _environment;
        public AddHomePageImagesservice(IDataBaseContext context, IHostingEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        public ResultDto Execute(requestAddHomePageImagesDto request)
        {
            var ResultUpload = UploadFile(request.file);
            HomPageImages homPageImages = new HomPageImages()
            {
                Link = request.link,
                Src = ResultUpload.FileNameAddress,
                imageLocation=request.imageLocation 
            };

            _context.HomPageImages.Add(homPageImages);

            _context.SaveChanges();

            return new ResultDto()
            {
                IsSuccess = true,

            };




        }



        private UploadDto UploadFile(IFormFile file)
        {
            if (file != null)
            {
                string folder = $@"images\HomePages\ImagesHome\";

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
