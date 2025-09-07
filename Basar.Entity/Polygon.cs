namespace Basar.Entity
{
    public class Polygon
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Wkt { get; set; } = string.Empty;
        // Poligonların şimdilik ayrı bir isme ihtiyacı yok.
    }
}