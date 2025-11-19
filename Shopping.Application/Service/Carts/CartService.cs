using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shopping.Application.Interface.Context;
using Shopping.Application.Service.Users.Command.RegisterUser;
using Shopping.Common.Dto;
using Shopping.Domain.Entities.Carts;
using Shopping.Domain.Entities.Users;
using System.Security.Claims;




namespace Shopping.Application.Service.Carts
{
    public class CartService : ICartService
    {

        private readonly IDataBaseContext _context;
       


        public CartService(IDataBaseContext context, IRegisterUserService registerUserService)
        {
            _context = context;

        }
        public ResultDto Add(long CartItemId)
        {
            var cartitem = _context.cartItems.Find(CartItemId);
            cartitem.Count++;
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true
            };
        }
        public ResultDto LowOff(long CartItemId)
        {
            var cartitem = _context.cartItems.Find(CartItemId);
            if (cartitem.Count <= 1)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "حداقل تعدا انتخابی یک می باشد"

                };
            }
            else
            {
                cartitem.Count--;
                _context.SaveChanges();
            }

            return new ResultDto()
            {
                IsSuccess = true
            };
        }


        public void ClearCart(long CartId)
        {
        
            var cartItems = _context.cartItems.Where(c => c.CartId == CartId).ToList();
            _context.cartItems.RemoveRange(cartItems);
            var cart = _context.Carts.FirstOrDefault(c => c.Id == CartId);
            if (cart != null)
            {
                new CartDto()
                {
                      ProductCount=0,
                       SumAmount=0
                };
                _context.SaveChanges();
            }

        }


        public ResultDto AddToCart(long ProductId, Guid BrowserId, string UserId)
        {
            var cart = _context.Carts.Where(p => p.BrowserId == BrowserId &&p.Finished==false).FirstOrDefault();

            if (cart == null)
            {
                Cart newCart = new Cart()
                {
                    Finished = false,
                    BrowserId = BrowserId,
                    UserId = int.Parse(UserId)



                };


                _context.Carts.Add(newCart);
                _context.SaveChanges();
                cart = newCart;
            }

            var product = _context.Products.Find(ProductId);
            var cartItem = _context.cartItems.Where(p => p.ProductId == ProductId && p.CartId == cart.Id).FirstOrDefault();
            if (cartItem != null)
            {
                cartItem.Count++;
            }
            else
            {
                CartItem newcartItem = new CartItem()
                {
                    Cart = cart,
                    Count = 1,
                    Price = product.price,
                    Product = product,
                };
                _context.cartItems.Add(newcartItem);
                _context.SaveChanges();



            }
            return new ResultDto
            {
                IsSuccess = true,
                Message = $"محصول {product.Name}با موفقیت به سبد خرید شما اضافه شد "
            };

        }

        public ResultDto CartList(long ProductId, Guid BrowserId)
        {
            throw new NotImplementedException();
        }

        public ResultDto<CartDto> GetMyCart(Guid BrowserId, long? UserId)
        {
            try
            {


                var cart = _context.Carts
                    .Include(p => p.cartItems)
                    .ThenInclude(p => p.Product)
                    .ThenInclude(p => p.ProductsImages)
                    .Where(p => p.BrowserId == BrowserId)
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefault();

    

                if (UserId != null)
                {
                    var user = _context.Users.Find(UserId);
                    cart.User = user;
                    _context.SaveChanges();
                }

                return new ResultDto<CartDto>()
                {


                    Data = new CartDto()
                    {
                        ProductCount = cart.cartItems.Count(),
                        SumAmount = cart.cartItems.Sum(p => p.Price * p.Count),
                        CartId = cart.Id,
                        CartItems = cart.cartItems.Select(p => new CartItemDto
                        {
                            Count = p.Count,
                            Price = p.Price,
                            Product = p.Product.Name,
                            Id = p.Id,
                            Images = p.Product?.ProductsImages?.FirstOrDefault()?.Src ?? "",
                        }).ToList(),
                    },
                    IsSuccess = true,
                };

            }



            catch (Exception ex)
            {

                throw;
            }


        }

        public ResultDto RemoveFromCart(long ProductId, Guid BrowserId)
        {
            var cartitem = _context.cartItems.Where(p => p.Cart.BrowserId == BrowserId).FirstOrDefault();
            if (cartitem != null)
            {
                cartitem.IsREmoved = true;
                cartitem.RemoveTime = DateTime.Now;

                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "محصول از سبد خرید شما حذف شد"
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "محصول یافت نشد"
                };
            }

        }
    }

}
