namespace NashelServer.DataBase.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string ArtistName { get; set; }
        public string ReleaseTitle { get; set; }
        public string Genre { get; set; }
        public string Format { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? CoverUrl { get; set; }
        public string? Description { get; set; }
        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}
