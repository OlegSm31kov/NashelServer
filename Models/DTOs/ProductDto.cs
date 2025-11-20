using NashelServer.DataBase.Entities;
using System.ComponentModel.DataAnnotations;

namespace NashelServer.Models.DTOs
{
    public class ProductDto
    {
        public string ArtistName { get; set; } = null!;
        public string ReleaseTitle { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Format { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? CoverUrl { get; set; }
        public string? Description { get; set; }
        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}
