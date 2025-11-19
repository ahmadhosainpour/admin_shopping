using Shopping.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.HomePages
{
    public class HomPageImages : BaseEntity
    {
        public string Src { get; set; }
        public string Link { get; set; }
        public ImageLocation imageLocation { get; set; }

 


    }
    public enum ImageLocation
    {
        L1 = 0,
        L2 = 1,
        R1 = 3,
        CenterFullScreen = 4,
        G1 = 5,
        G2 = 6
    }
}
