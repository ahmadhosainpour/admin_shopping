using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage;
using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.RemoveUser
{
    public class RemoveUserservicecs : IRemoveUserservicecs
    {

        private readonly IDataBaseContext _Context;
        public RemoveUserservicecs(IDataBaseContext Context)
        {
            _Context = Context;
        }


        public ResultDto Execute(long UserId)
        {

            var user = _Context.Users.Find(UserId);
            if (user == null)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "کاربر یافت نشد"
                };
            }
            user.IsREmoved = true;
            user.RemoveTime = DateTime.Now;
            _Context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "کاربر با موفقیت حذف شد"
            };

        }


    }
}
