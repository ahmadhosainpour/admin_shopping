using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;

namespace Shopping.Application.Service.Common.Queries.GetCategory
{
    public class GetCategoryService : IGetCategoryService
    {
        private readonly IDataBaseContext _context;
        public GetCategoryService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<CategoryDto>> Execute()
        {
            var category = _context.Categories.Where(p => p.ParentCategoryId == null).ToList().Select(propa=>new CategoryDto()
            {
                CategoryName = propa.Name,
                CatId = propa.Id,
            }).ToList();

            return new ResultDto<List<CategoryDto>>()
            {
                Data = category,
                IsSuccess = true
            };

        }
    }
}
