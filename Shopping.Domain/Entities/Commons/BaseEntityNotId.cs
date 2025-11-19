using System;

namespace Shopping.Domain.Entities.Commons
{
    public abstract class BaseEntityNotId  
    { 
        public DateTime? InsertTime { get; set; }
        public DateTime? UpdateTime { get; set; }
        public bool IsRemoved { get; set; } = false;
        public DateTime? RemoveTime { get; set; }
    }
}
