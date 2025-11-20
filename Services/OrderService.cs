using Microsoft.EntityFrameworkCore;
using NashelServer.DataBase.Contexts;
using NashelServer.DataBase.Entities;
using NashelServer.Models.DTOs;

namespace NashelServer.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(Guid userId, string? shippingAddress, string? comment, CancellationToken cancellationToken);
        Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken);
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId, Guid userId, CancellationToken cancellationToken);
        Task<bool> UpdateStatusAsync(Guid orderId, string newStatus, CancellationToken cancellationToken); // добавили
    }


    public class OrderService : IOrderService
    {
        private readonly MyDbContext _context;

        public OrderService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDto> CreateOrderAsync(
            Guid userId,
            string? shippingAddress,
            string? comment,
            CancellationToken cancellationToken)
        {
            // Загружаем товары из корзины пользователя
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync(cancellationToken);

            if (!cartItems.Any())
                throw new InvalidOperationException("Корзина пуста, нельзя оформить заказ");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                Status = "В сборке",
                ShippingAddress = shippingAddress,
                Comment = comment,
                Items = cartItems.Select(ci => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                }).ToList()
            };

            _context.Orders.Add(order);

            // уменьшаем stock у товаров
            foreach (var item in order.Items)
            {
                var product = await _context.Products.FindAsync(new object[] { item.ProductId }, cancellationToken);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                }
            }

            // очищаем корзину пользователя
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync(cancellationToken);

            // возвращаем DTO
            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                Comment = order.Comment,
                TotalPrice = order.Items.Sum(i => i.UnitPrice * i.Quantity),
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ArtistName = i.Product.ArtistName,
                    ReleaseTitle = i.Product.ReleaseTitle,
                    Format = i.Product.Format,
                    CoverUrl = i.Product.CoverUrl,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };
        }

        public async Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken)
        {
            // Проекция с использованием навигаций (EF выполнит нужные JOIN)
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    CreatedAt = o.CreatedAt,
                    Status = o.Status,
                    ShippingAddress = o.ShippingAddress,
                    Comment = o.Comment,
                    TotalPrice = o.Items.Sum(it => it.UnitPrice * it.Quantity),
                    Items = o.Items.Select(it => new OrderItemDto
                    {
                        ProductId = it.ProductId,
                        ArtistName = it.Product.ArtistName,
                        ReleaseTitle = it.Product.ReleaseTitle,
                        Format = it.Product.Format,
                        CoverUrl = it.Product.CoverUrl,
                        UnitPrice = it.UnitPrice,
                        Quantity = it.Quantity
                    }).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId, Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    CreatedAt = o.CreatedAt,
                    Status = o.Status,
                    ShippingAddress = o.ShippingAddress,
                    Comment = o.Comment,
                    TotalPrice = o.Items.Sum(it => it.UnitPrice * it.Quantity),
                    Items = o.Items.Select(it => new OrderItemDto
                    {
                        ProductId = it.ProductId,
                        ArtistName = it.Product.ArtistName,
                        ReleaseTitle = it.Product.ReleaseTitle,
                        Format = it.Product.Format,
                        CoverUrl = it.Product.CoverUrl,
                        UnitPrice = it.UnitPrice,
                        Quantity = it.Quantity
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> UpdateStatusAsync(Guid orderId, string newStatus, CancellationToken cancellationToken)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
            if (order == null) return false;

            order.Status = newStatus;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}