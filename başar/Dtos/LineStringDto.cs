namespace basar.DTOs
{
    public class LineStringDto
    {
        public int Id { get; set; } // YENİ
        public string Name { get; set; } = string.Empty; // YENİ
        public string Wkt { get; set; } = string.Empty;
    }
}