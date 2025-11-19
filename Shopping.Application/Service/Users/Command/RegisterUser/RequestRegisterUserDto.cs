using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Service.Users.Command.RegisterUser
{
    public  class RequestRegisterUserDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }

        public string PassWord { get; set; }
        public string RePassWord { get; set; }
        public List<RolesInRegisterUserDto> roles { get; set; }




    }
}
