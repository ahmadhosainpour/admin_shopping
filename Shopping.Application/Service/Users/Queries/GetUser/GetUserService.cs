using Shopping.Application.Interface.Context;
using Shopping.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Shopping.Application.Service.Users.Queries.GetUsers
{
    public class GetUserService : IGetUserService
    {
        private readonly IDataBaseContext _context;    //for releation to database can not use databasecontext because it is in above layer for this reason we must use interface 


        public GetUserService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultGetUserDto Execute(RequestGetUserDto request)
        {
            var users = _context.Users.AsQueryable();//create query from users
            if (!string.IsNullOrWhiteSpace(request.SearchKey))
            {
                users = users.Where(p => p.FullName.Contains(request.SearchKey) && p.Email.Contains(request.SearchKey));


            }

            int rowsCount = 0;
           var userlist= users.ToPaged(request.Page, 20, out rowsCount).Select(p => new GetUsersDto
            {
                Email = p.Email,
                FulName = p.FullName,
                ID=p.Id,
                IsActive=p.IsActive
               

           }).ToList();
            return new ResultGetUserDto
            {
                Rows = rowsCount,
                Users = userlist
            };

        }
    }
}
