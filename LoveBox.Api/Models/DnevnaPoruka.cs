namespace LoveBox.Api.Models
{
    public class DnevnaPoruka
    {
        public int Id { get; set; }
        public Guid ParId {  get; set; }
        public Par Par { get; set; } = null!;

        public string Tekst {  get; set; }=string.Empty;
        public DateTime DatumPrikaza {  get; set; } //Dan kad postaje vidljiva (mozda ovo i izbacim posle)
        public bool Procitano {  get; set; }=false;
    }
}
