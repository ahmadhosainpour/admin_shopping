using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Internal;
using Shopping.Application.Service.Users.Command.EditUser;
using Shopping.Application.Service.Users.Command.RegisterUser;
using Shopping.Application.Service.Users.Command.RemoveUser;
using Shopping.Application.Service.Users.Command.UserLogin;
using Shopping.Application.Service.Users.Command.UserSatateChange;
using Shopping.Application.Service.Users.Queries.GetRoles;
using Shopping.Application.Service.Users.Queries.GetUsers;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Users;

namespace EndPoint.Site.Areas.Admin.Controllers
{


    [Area("Admin")]
    public class UserController : Controller
    {

        private readonly IGetUserService _getUserService;
        private readonly IGetRoleService _getRoleService;
        private readonly IRegisterUserService _RegisterUserService;
        private readonly IRemoveUserservicecs _RemoveUserservicecs;
        private readonly IStateChangeService _StateChangeService;
        private readonly IEditUserSevice _EditUserSevice;
        private readonly IUserLoginService _UserLoginService;



        public UserController(IGetUserService getUserService, IGetRoleService getRoleService, IRegisterUserService RegisterUserService, 
            IRemoveUserservicecs RemoveUserservicecs, IStateChangeService StateChangeService, IEditUserSevice EditUserSevice, IUserLoginService UserLoginService)
        {
            _getUserService = getUserService;
            _getRoleService = getRoleService;
            _RegisterUserService = RegisterUserService;
            _RemoveUserservicecs = RemoveUserservicecs;
            _StateChangeService = StateChangeService;
            _EditUserSevice = EditUserSevice;
            _UserLoginService = UserLoginService;
           
        }

        [HttpGet]
        public IActionResult Index(string searchkey, int page = 1)
        {

            var user = _getUserService.Execute(new RequestGetUserDto
            {
                Page = page,
                SearchKey = searchkey
            });

            return View(user);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var result = _getRoleService.Execute();
            if (result == null || result.Data == null)
            {
                throw new Exception("RoleService returned null data!");
            }
            ViewBag.roles = new SelectList(result.Data, "ID", "Name");
            return View();
        }

        [HttpPost]
        public IActionResult Create(string Email, string FullName, long RoleId, string PassWord, string RePassWord)
        {

            var result = _RegisterUserService.Execute(new RequestRegisterUserDto
            {
                Email = Email,
                FullName = FullName,
                roles = new List<RolesInRegisterUserDto>()
                {
                    new RolesInRegisterUserDto()
                    {
                        Id = RoleId
                    }
                },
                PassWord = PassWord,
                RePassWord = RePassWord
            });




            return Json(result);
        }


        [HttpPost]
        public IActionResult Delete(long UserId)

        {
            var result = _RemoveUserservicecs.Execute(UserId);

            return Json(result);
        }


        [HttpPost]
        public IActionResult UserSatusChange(long UserId)
        {


            return Json(_StateChangeService.Execute(UserId));
        }


        [HttpPost]
        public IActionResult Edit(long UserId, string Fullname)
        {
          

            return Json(_EditUserSevice.Execute(new RequestEditUserDto
            {
                UserId = UserId,    
                FullName= Fullname
            }));
        }
        [HttpGet]
        public IActionResult login ()
        {


        return View();  
        }

        [HttpPost]
        public IActionResult login(string UserName, string PassWord)
        {
            var result=_UserLoginService.Execute(UserName, PassWord);

            return Json(result);
        }






    }
}



