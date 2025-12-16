namespace Samu.API.Model
{
    public class Video
    {
        public string Id { get; set; } = default!;

        public string Title { get; set; } = default!;

        public string Description { get; set; } = default!;

        public string Url { get; set; } = default!;

        public string Category { get; set; } = default!;

        public DateTime Date { get; set; }
    }
}
