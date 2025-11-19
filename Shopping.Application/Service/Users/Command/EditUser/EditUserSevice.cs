using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.EditUser
{
    public class EditUserSevice : IEditUserSevice
    {
        private readonly IDataBaseContext _context;
        public EditUserSevice(IDataBaseContext context)
        {
            _context = context;
        }

        public ResultDto Execute(RequestEditUserDto Request)
        {
            var user = _context.Users.Find(Request.UserId);
            if (user == null)
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "کاربر یافت نشد"
                };
            }
            user.FullName = Request.FullName;
            _context.SaveChanges();


            return new ResultDto
            {
                IsSuccess = true,
                Message = "ویرایش کاربر با موفقیت انجام شد"
            };
        }
    }

}