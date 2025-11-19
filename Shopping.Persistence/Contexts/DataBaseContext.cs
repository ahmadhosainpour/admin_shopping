using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Application.Service.Common.Queries.GetHomePageImages;
using Shopping.Common.Roles;
using Shopping.Domain.Entities.Carts;
using Shopping.Domain.Entities.Commons;
using Shopping.Domain.Entities.HomePages;
using Shopping.Domain.Entities.Products;
using Shopping.Domain.Entities.Users;
using System;
using System.Linq;
using System.Linq.Expressions;
using Shopping.Domain.Entities.HomePages;
using Shopping.Domain.Entities.Finance;
using Shopping.Domain.Entities.Orders;

namespace Shopping.Persistence.Contexts
{
    public class DataBaseContext : DbContext, IDataBaseContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<UserInRole> UserInRoles { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<ProductFeatures> ProductFeatures { get; set; }
        public DbSet<HomPageImages> HomPageImages { get; set; }
        public DbSet<slider> Sliders { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> cartItems { get; set; }
        public DbSet<RequestPay> RequestPays { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderDetail> orderDetails { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().HasOne(p=>p.user).WithMany(p=>p.Orders).OnDelete(DeleteBehavior.NoAction); //نادیده گرفتن foreign key
            modelBuilder.Entity<Order>().HasOne(p => p.RequestPay ).WithMany(p => p.Orders).OnDelete(DeleteBehavior.NoAction); //نادیده گرفتن foreign key
            base.OnModelCreating(modelBuilder);

            // ✅ Seed roles with static data only
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = nameof(UserRole.Admin) },
                new Role { Id = 2, Name = nameof(UserRole.User) },
                new Role { Id = 3, Name = nameof(UserRole.Guest) }



            );





            //modelBuilder.Entity<User>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<Role>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<UserInRole>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<Category>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<ProductImages>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<ProductFeatures>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<slider>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<HomPageImages>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<Cart>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<CartItem>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<RequestPay>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<Order>().HasQueryFilter(p => !p.IsREmoved);
            //modelBuilder.Entity<OrderDetail >().HasQueryFilter(p => !p.IsREmoved);



            // ✅ Configure all entities that inherit BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    // 1. Add soft-delete query filter
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var prop = Expression.Property(parameter, nameof(BaseEntity.IsREmoved));
                    var filter = Expression.Lambda(
                        Expression.Equal(prop, Expression.Constant(false)),
                        parameter
                    );
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);

                    // 2. Set default UpdateTime using SQL (instead of DateTime.Now)
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.UpdateTime))
                        .HasDefaultValueSql("GETDATE()");
                }
            }

            // ✅ Prevent multiple cascade delete paths globally
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                         .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // ✅ Explicitly define Product–Category relationship (optional clarity)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ Unique email for users
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
