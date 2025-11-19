using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Domain.Entities.Commons
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; }
        public DateTime UpdateTime { get; set; } 
        public bool IsREmoved { get; set; } = false;
        public DateTime RemoveTime { get; set; }


    }
    public abstract class BaseEntity:BaseEntity<long>
    {
        
    }
}
