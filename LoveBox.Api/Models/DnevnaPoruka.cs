namespace LoveBox.Api.Models
{
    public class DnevnaPoruka
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ParId { get; set; }
        public Par Par { get; set; } = null!;

        public string Tekst { get; set; } = string.Empty;
        public DateTime DatumPrikaza { get; set; } // Dan kad postaje vidljiva
        public bool Procitano { get; set; } = false;

        public DateTime PoslednjaIzmenaUtc { get; set; } = DateTime.UtcNow;
    }
}
