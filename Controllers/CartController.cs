using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NashelServer.Services;
using NashelServer.Models.DTOs;

namespace NashelServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // корзина доступна только авторизованным
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // Вспомогательный метод для извлечения Id пользователя из токена
        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("Не удалось получить идентификатор пользователя из токена");

            return Guid.Parse(userIdClaim);
        }

        // Получить корзину
        [HttpGet]
        public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var cart = await _cartService.GetCartAsync(userId, cancellationToken);
            return Ok(cart);
        }

        // Добавить товар
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request, CancellationToken cancellationToken)
        {
            if (request.Quantity <= 0)
                return BadRequest(new { error = "Quantity must be greater than 0" });

            var userId = GetUserId();
            var item = await _cartService.AddToCartAsync(userId, request.ProductId, request.Quantity, cancellationToken);
            return Ok(item);
        }

        // Обновить количество
        [HttpPut("update")]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateCartQuantityRequest request, CancellationToken cancellationToken)
        {
            if (request.Quantity <= 0)
                return BadRequest(new { error = "Quantity must be greater than 0" });

            var userId = GetUserId();
            var success = await _cartService.UpdateQuantityAsync(userId, request.ProductId, request.Quantity, cancellationToken);
            if (!success)
                return NotFound(new { error = "Item not found in cart" });

            return Ok(new { message = "Quantity updated" });
        }

        // Удалить товар
        [HttpDelete("remove/{productId:guid}")]
        public async Task<IActionResult> RemoveFromCart(Guid productId, CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var success = await _cartService.RemoveFromCartAsync(userId, productId, cancellationToken);
            if (!success)
                return NotFound(new { error = "Item not found in cart" });

            return NoContent();
        }

        // Очистить корзину
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart(CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            await _cartService.ClearCartAsync(userId, cancellationToken);
            return NoContent();
        }
    }

    // Модели запросов
    public class AddToCartRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartQuantityRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
