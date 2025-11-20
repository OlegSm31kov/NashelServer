using System.Text.Json.Serialization;

namespace NashelServer.DataBase.Entities
{
    public class Track
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }

        public string Side { get; set; } = null!;
        public int Index { get; set; }
        public string TrackNumber => $"{Side}{Index}";

        public string Title { get; set; } = null!;
        public int? DurationSeconds { get; set; }

        [JsonIgnore]
        public Product Product { get; set; } = null!;

    }
}

