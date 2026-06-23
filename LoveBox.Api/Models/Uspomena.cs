namespace LoveBox.Api.Models
{
    public class Uspomena
    {
        public int Id { get; set; }
        public Guid ParId { get; set; } // Veza sa parom
        public Par Par { get; set; } = null!;

        public DateTime Datum { get; set; }
        public string Naslov { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;


    }
}
