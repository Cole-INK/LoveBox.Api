namespace LoveBox.Api.Models
{
    public class Par
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string PairingCode { get; set; } = string.Empty; // Npr. PIKI-8421
        public DateTime DatumKreiranja { get; set; } = DateTime.UtcNow;

        public string SosPoruka { get; set; } = "Nedostaješ mi Piki ❤️";

        // Navigacija
        public List<Kupon> Kuponi { get; set; } = new();
        public List<Uspomena> Uspomene { get; set; } = new();
        public List<DnevnaPoruka> DnevnePoruke { get; set; }
    }
}
