namespace LoveBox.Api.Models
{
    public class Uspomena
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ParId { get; set; } // Veza sa parom
        public Par Par { get; set; } = null!;

        public DateTime Datum { get; set; }
        public string Naslov { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;

        public DateTime PoslednjaIzmenaUtc { get; set; } = DateTime.UtcNow;
    }
}
