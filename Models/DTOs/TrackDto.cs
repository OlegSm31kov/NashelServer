namespace NashelServer.Models.DTOs
{
    public class TrackDto
    {
        public string Side { get; set; } = null!;
        public int Index { get; set; }
        public string Title { get; set; } = null!;
        public int? DurationSeconds { get; set; }
    }
}
