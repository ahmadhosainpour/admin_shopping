using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.UserSatateChange
{
    public class StateChangeService:IStateChangeService
    {
        private readonly IDataBaseContext _Context;

        public StateChangeService(IDataBaseContext Context)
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
                    Message="کاربری یافت نشد"
                };
              
                
            }
            if (user.IsActive)
            {
                user.IsActive = false;
            }
            else
            {
                user.IsActive = true;
            }

                user.UpdateTime = DateTime.Now;
            _Context.SaveChanges();

            return new ResultDto()
            {
                IsSuccess = true,
                Message = "وضعیت کاربر تغییر کرد "
            };
        }
    }
}
