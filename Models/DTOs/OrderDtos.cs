namespace NashelServer.Models.DTOs
{
    public class CreateOrderRequest
    {
        public Guid UserId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; } = new();
        public string ShippingAddress { get; set; } = string.Empty;
        public string? Comment { get; set; }
    }

    public class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class OrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ArtistName { get; set; } = null!;
        public string ReleaseTitle { get; set; } = null!;
        public string? Format { get; set; }
        public string? CoverUrl { get; set; }
        public decimal UnitPrice { get; set; }    // цена на момент заказа
        public int Quantity { get; set; }
    }

    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }   // итоговая сумма
        public string? ShippingAddress { get; set; }
        public string? Comment { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
