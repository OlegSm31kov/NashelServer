using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NashelServer.Extensions;
using NashelServer.Models.DTOs;
using NashelServer.Services;
using System.Security.Claims;

namespace NashelServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            if (request == null) return BadRequest(new { error = "Request body is required" });

            try
            {
                var order = await _orderService.CreateOrderAsync(userId, request.ShippingAddress, request.Comment, cancellationToken);
                return CreatedAtAction(nameof(GetOrder), new { orderId = order.Id }, order);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "CreateOrder validation failed for user {UserId}", userId);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateOrder failed for user {UserId}", userId);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            var orders = await _orderService.GetUserOrdersAsync(userId, cancellationToken);
            return Ok(orders);
        }

        [HttpGet("user/{userId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetOrdersByUser(Guid userId, CancellationToken cancellationToken)
        {
            var orders = await _orderService.GetUserOrdersAsync(userId, cancellationToken);

            return Ok(orders);
        }


        [HttpGet("{orderId:guid}")]
        public async Task<IActionResult> GetOrder(Guid orderId, CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var order = await _orderService.GetOrderByIdAsync(orderId, userId, cancellationToken);
            if (order == null) return NotFound(new { error = "Order not found" });

            return Ok(order);
        }

        [HttpPut("{orderId:guid}/status")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateStatus(Guid orderId, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Status))
                return BadRequest(new { error = "Status is required" });

            try
            {
                var success = await _orderService.UpdateStatusAsync(orderId, request.Status, cancellationToken);
                if (!success) return NotFound(new { error = "Order not found" });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateStatus failed for order {OrderId}", orderId);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }

    public class CreateOrderRequest
    {
        public string? ShippingAddress { get; set; }
        public string? Comment { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        public string Status { get; set; } = null!;
    }
}
