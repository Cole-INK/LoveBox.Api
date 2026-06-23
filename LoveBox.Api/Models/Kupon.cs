namespace LoveBox.Api.Models
{
    public class Kupon
    {
        public int Id { get; set; }
        public Guid ParId { get; set; } // Veza sa parom
        public Par Par { get; set; } = null!;

        public string Naslov { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public string Ikona { get; set; } = string.Empty;
        public bool Iskoriscen { get; set; } = false;
    }
}
