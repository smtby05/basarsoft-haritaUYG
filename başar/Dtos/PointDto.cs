namespace basar.DTOs
{
    public class PointDto
    {
        public int Id { get; set; } // Bunu ekledik
        public string Name { get; set; } = string.Empty;
        public string Wkt { get; set; } = string.Empty;
    }
}