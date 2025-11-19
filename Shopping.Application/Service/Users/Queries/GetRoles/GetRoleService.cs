using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Queries.GetRoles
{
    public  class GetRoleService:IGetRoleService
    {
        private readonly IDataBaseContext _Context;
        public GetRoleService(IDataBaseContext Context)
        {
            _Context = Context;

        }

        public ResultDto<List<RolesDto>> Execute()
        {
            var roles = _Context.Roles.ToList().Select(r => new RolesDto
            {
               ID=r.Id,
               Name=r.Name,
            }).ToList();

            return new ResultDto<List<RolesDto>>()
            {
                Data = roles,
                IsSuccess = true,
                Message = ""

            };  
        }
    }
}
