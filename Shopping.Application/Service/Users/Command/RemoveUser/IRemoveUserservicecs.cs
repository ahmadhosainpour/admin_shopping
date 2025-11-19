using Shopping.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.RemoveUser
{
    public interface IRemoveUserservicecs
    {
        ResultDto Execute(long UserId);
    }
}
