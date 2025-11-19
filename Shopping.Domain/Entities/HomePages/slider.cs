using Shopping.Domain.Entities.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.HomePages
{
    public class slider:BaseEntity
    {
        public string  Src { get; set; }

        public string Link { get; set; }
        public int ClickCount { get; set; }
    }
}
