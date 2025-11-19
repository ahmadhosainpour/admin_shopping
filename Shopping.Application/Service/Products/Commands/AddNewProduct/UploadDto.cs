using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Commands.AddNewProduct
{
    public class UploadDto
    {
        public long Id { get; set; }
        public bool status { get; set; }
        public string FileNameAddress { get; set; }
    }
}
