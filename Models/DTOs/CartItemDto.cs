namespace NashelServer.Models.DTOs
{
    public class CartItemDto
    {
        public Guid ProductId { get; set; }
        public string ArtistName { get; set; } = null!;
        public string ReleaseTitle { get; set; } = null!;
        public string Format { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? CoverUrl { get; set; }
        public int Stock { get; set; }
    }
}
