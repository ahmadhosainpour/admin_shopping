using Microsoft.EntityFrameworkCore;
using Shopping.Domain.Entities.Carts;
using Shopping.Domain.Entities.Finance;
using Shopping.Domain.Entities.HomePages;
using Shopping.Domain.Entities.Orders;
using Shopping.Domain.Entities.Products;
using Shopping.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Application.Interface.Context
{
    public  interface IDataBaseContext
    {
        DbSet<User> Users { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<UserInRole> UserInRoles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<ProductFeatures> ProductFeatures { get; set; }
        public DbSet<slider> Sliders { get; set; }
        public DbSet<HomPageImages> HomPageImages { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> cartItems { get; set; }
        public DbSet<RequestPay> RequestPays { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderDetail> orderDetails { get; set; }






        int SaveChanges(bool acceptAllChangeOnSuccess);
        int SaveChanges();

        Task<int> SaveChangesAsync(bool acceptAllChangeOnSuccess, CancellationToken cancellationToken = new CancellationToken());
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken());

    }
}
