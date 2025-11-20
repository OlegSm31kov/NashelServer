using Microsoft.EntityFrameworkCore;
using NashelServer.DataBase.Contexts;
using NashelServer.DataBase.Entities;
using NashelServer.Models.DTOs;

namespace NashelServer.Services
{
    public interface ICartService
    {
        Task<IReadOnlyList<CartItemDto>> GetCartAsync(Guid userId, CancellationToken cancellationToken);
        Task<CartItemDto> AddToCartAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken);
        Task<bool> RemoveFromCartAsync(Guid userId, Guid productId, CancellationToken cancellationToken);
        Task<bool> UpdateQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken);
        Task ClearCartAsync(Guid userId, CancellationToken cancellationToken);
    }

    public class CartService : ICartService
    {
        private readonly MyDbContext _context;

        public CartService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<CartItemDto>> GetCartAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .Select(c => new CartItemDto
                {
                    ProductId = c.ProductId,
                    ArtistName = c.Product.ArtistName,
                    ReleaseTitle = c.Product.ReleaseTitle,
                    Format = c.Product.Format,
                    Price = c.Product.Price,
                    Quantity = c.Quantity,
                    CoverUrl = c.Product.CoverUrl,
                    Stock = c.Product.Stock
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<CartItemDto> AddToCartAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, cancellationToken);

            if (cartItem is null)
            {
                cartItem = new CartItem
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                };

                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            await _context.SaveChangesAsync(cancellationToken);

            var product = await _context.Products.FirstAsync(p => p.Id == productId, cancellationToken);

            return new CartItemDto
            {
                ProductId = product.Id,
                ArtistName = product.ArtistName,
                ReleaseTitle = product.ReleaseTitle,
                Format = product.Format,
                Price = product.Price,
                Quantity = cartItem.Quantity,
                CoverUrl = product.CoverUrl
            };
        }

        public async Task<bool> RemoveFromCartAsync(Guid userId, Guid productId, CancellationToken cancellationToken)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, cancellationToken);

            if (cartItem is null)
                return false;

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> UpdateQuantityAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId, cancellationToken);

            if (cartItem is null)
                return false;

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task ClearCartAsync(Guid userId, CancellationToken cancellationToken)
        {
            var items = await _context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync(cancellationToken);

            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}