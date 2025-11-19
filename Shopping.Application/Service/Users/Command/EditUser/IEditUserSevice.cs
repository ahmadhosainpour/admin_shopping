using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.EditUser
{
    public interface IEditUserSevice
    {
        ResultDto Execute(RequestEditUserDto Request );
    }
}
