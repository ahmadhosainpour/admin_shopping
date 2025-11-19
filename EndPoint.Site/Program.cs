using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Shopping.Application.Interface.Context;
using Shopping.Application.Interface.FacadePattern;
using Shopping.Application.Service.Common.Queries.GetCategory;
using Shopping.Application.Service.Common.Queries.GetHomePageImages;
using Shopping.Application.Service.Common.Queries.GetMenuItem;
using Shopping.Application.Service.Common.Queries.GetSlider;
using Shopping.Application.Service.HomePages.AddHomePageImages;
using Shopping.Application.Service.HomePages.AddNewSlider;
using Shopping.Application.Service.Products.Commands.AddNewProduct;
using Shopping.Application.Service.Products.Commands.RemoveProduct;
using Shopping.Application.Service.Products.FacadPattern;
using Shopping.Application.Service.Products.Queries.GetProductForAdmin;
using Shopping.Application.Service.Users.Command.EditUser;
using Shopping.Application.Service.Users.Command.RegisterUser;
using Shopping.Application.Service.Users.Command.RemoveUser;
using Shopping.Application.Service.Users.Command.UserLogin;
using Shopping.Application.Service.Users.Command.UserSatateChange;
using Shopping.Application.Service.Users.Queries.GetRoles;
using Shopping.Application.Service.Users.Queries.GetUsers;
using Shopping.Persistence.Contexts;
using Shopping.Application.Service.Common.Queries.GetHomePageImages;
using Shopping.Application.Service.Carts;
using Shopping.Application.Service.Finance.Command.AddREquestPay;
using Shopping.Common.Roles;
using EndPoint.Site.Utilities;
using Shopping.Application.Services.Fainances.Queries.GetRequestPayService;
using Shopping.Application.Service.Order.Commands.AddNewOrder;
using Shopping.Application.Service.Order.Query.GetUserOrders;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DataBaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(UserRole.Admin, policy => policy.RequireRole(UserRole.Admin));
    options.AddPolicy(UserRole.User, policy => policy.RequireRole(UserRole.User));
    options.AddPolicy(UserRole.Guest, policy => policy.RequireRole(UserRole.Guest));
});
builder.Services.AddAuthentication(options =>
{
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
{
    options.LoginPath = new PathString("/");
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5.0);
});

builder.Services.AddScoped<IDataBaseContext, DataBaseContext>();
builder.Services.AddScoped<IGetRoleService, GetRoleService>();
builder.Services.AddScoped<IGetUserService, GetUserService>();
builder.Services.AddScoped<IRegisterUserService, RegisterUserService>();
builder.Services.AddScoped<IRemoveUserservicecs, RemoveUserservicecs>();
builder.Services.AddScoped<IStateChangeService, StateChangeService>();
builder.Services.AddScoped<IEditUserSevice, EditUserSevice>();
builder.Services.AddScoped<IUserLoginService, UserLoginService>();
builder.Services.AddScoped<IGetProductForAdminService, GetProductForAdminService>();
builder.Services.AddScoped<IFacadePattern, FacadePattern>();
builder.Services.AddScoped<IRemoveProductService, RemoveProductService>();
builder.Services.AddScoped<IGetMenuItemService, GetMenuItemService>();
builder.Services.AddScoped<IGetCategoryService, GetCategoryService>();
builder.Services.AddScoped<IAddNewSliderService, AddNewSliderService>();
builder.Services.AddScoped<IGetSliderservice, GetSliderservice>();
builder.Services.AddScoped<IAddHomePageImagesservice, AddHomePageImagesservice>();
builder.Services.AddScoped<IGetHomePageImageService, GetHomePageImageService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IAddRequestPayService, AddRequestPayService>();
builder.Services.AddScoped<CookiesManager>();
builder.Services.AddScoped<IGetRequestPayService, GetRequestPayService>();
builder.Services.AddScoped<IAddNewOrderService, AddNewOrderService>();
builder.Services.AddScoped<IGetUserOrdersService, GetUserOrdersService>();







var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Authentication}/{action=Login}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");




app.Run();
