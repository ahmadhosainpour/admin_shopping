using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Shopping.Application.Service.Products.Commands.AddNewProduct;
using Shopping.Common.Dto;
using Shopping.Application.Interface.Context;
using Shopping.Domain.Entities.HomePages;

namespace Shopping.Application.Service.HomePages.AddNewSlider
{
    public class AddNewSliderService : IAddNewSliderService
    {
        private readonly IHostingEnvironment _environment;
        private readonly IDataBaseContext _context;
        public AddNewSliderService(IHostingEnvironment environment, IDataBaseContext context)
        {
            _environment = environment;
            _context = context;
        }
        public ResultDto Execute(IFormFile file, string link)
        { 
           var ResultUpload=UploadFile(file);
            slider slider = new slider()
            {
                Link=link,
                Src=ResultUpload.FileNameAddress,
                
            };
            

            _context.Sliders.Add(slider);
          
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
                string folder = $@"images\HomePages\Slider\";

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

    
