using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Products.Queries.GetProductForSite
{
    public interface IGetProductForSiteService
    {
        ResultDto<ResultProductForSiteDto> Execute(Ordering ordering,string SearchKey, int pageSize, int Page, long? CatId);
        object Execute(string searchKey, int pageSize, int page, long? catId);
    }
    public enum Ordering
    {
        NotOrder=0,
        ///<summary>
        ///  'پربازدیدترین'
        ///</summary>
        MostVisited=1,
        ///   'پرفروش‌ترین‌'
        ///</summary>
        BestSelling=2,
        ///<summary>
        /// 'محبوب‌ترین'
        ///</summary>
        MostPopular=3,
        ///<summary>
        ///'جدیدترین'
        ///</summary>
        theNewest=4,
        ///<summary>
        ///'ارزان‌ترین'
        ///</summary>
        Cheapest=5,
        ///<summary>
        /// 'گران‌ترین'
        ///</summary>
        theMostExpensive=6
    }
}
