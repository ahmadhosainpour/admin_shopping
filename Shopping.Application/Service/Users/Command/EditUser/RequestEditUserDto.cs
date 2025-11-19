using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.EditUser
{
    public class RequestEditUserDto
    {

        public long UserId { get; set; }

        public string FullName { get; set; }
    }
}
