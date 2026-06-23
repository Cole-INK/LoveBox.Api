namespace LoveBox.Api.Models
{
    public class Par
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string PairingCode { get; set; } = string.Empty; // Npr. LOVE-ABCD2345
        public bool PartnerPovezan { get; set; } = false;        // Da li je kod već iskorišćen
        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;

        public string SosPoruka { get; set; } = "Nedostaješ mi ❤️";

        // Navigacija
        public List<Kupon> Kuponi { get; set; } = new();
        public List<Uspomena> Uspomene { get; set; } = new();
        public List<DnevnaPoruka> DnevnePoruke { get; set; } = new();
    }
}
