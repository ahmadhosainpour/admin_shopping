using Shopping.Application.Interface.Context;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Users;




namespace Shopping.Application.Service.Users.Command.RegisterUser
{
    public class RegisterUserService : IRegisterUserService
    {


        private readonly IDataBaseContext _context;


        public RegisterUserService(IDataBaseContext context)
        {
            _context = context;
        }



        public ResultDto<ResultRegisterUserDto> Execute(RequestRegisterUserDto request)
        {

            try
            {

                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return new ResultDto<ResultRegisterUserDto>()
                    {
                        Data = new ResultRegisterUserDto()
                        {
                            UserId = 0
                        },
                        Message = "پست الکترونیک را وارد نمایید",
                        IsSuccess = false

                    };
                }
                if (string.IsNullOrWhiteSpace(request.FullName))
                {
                    return new ResultDto<ResultRegisterUserDto>()
                    {
                        Data = new ResultRegisterUserDto()
                        {
                            UserId = 0
                        },
                        Message = "نام را وارد نمایید",
                        IsSuccess = false

                    };
                }
                if (request.PassWord != request.RePassWord)
                {
                    return new ResultDto<ResultRegisterUserDto>()
                    {
                        Data = new ResultRegisterUserDto()
                        {
                            UserId = 0
                        },
                        Message = "رمز عبور و تکرار آن برابر نیست",
                        IsSuccess = false

                    };
                }

                Domain.Entities.Users.User user = new Domain.Entities.Users.User()
                {
                    Email = request.Email,
                    FullName = request.FullName,
                    PassWord = BCrypt.Net.BCrypt.HashPassword(request.PassWord),

                };

                List<UserInRole> userInRoles = new List<UserInRole>();
                foreach (var item in request.roles)
                {
                    var roles = _context.Roles.Find(item.Id);
                    userInRoles.Add(new UserInRole
                    {
                        RoleId = roles.Id,
                        Role = roles,
                        User = user
                    });
                }

                user.UserInRoles = userInRoles;
                _context.Users.Add(user);
                _context.SaveChanges();
                return new ResultDto<ResultRegisterUserDto>()
                {
                    Data = new ResultRegisterUserDto()
                    {
                        UserId = 0
                    },
                    IsSuccess = false,
                    Message = "ثبت نام انجام شد !"

                };
            }
            catch (Exception)
            {
                return new ResultDto<ResultRegisterUserDto>()
                {
                    Data = new ResultRegisterUserDto()
                    {
                        UserId = 0
                    },
                    IsSuccess = false,
                    Message = "ثبت نام انجام نشد!"
                };
            }
        }
    }


}


