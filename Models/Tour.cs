namespace TourismKorea.Models
{
    public class Tour
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string DurationType { get; set; } = "часов";
        public string ImageUrl { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();
        public string Category { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public bool IsPopular { get; set; }
        public string[] Highlights { get; set; } = Array.Empty<string>();
        public string[] Included { get; set; } = Array.Empty<string>();
        public int MaxGroupSize { get; set; } = 20;
        public string[] SuitableFor { get; set; } = Array.Empty<string>();
        public string Recommendation { get; set; } = string.Empty;
    }
}