namespace Entities
{
    public class Pozajmica
    {
        public int Id { get; set; }
        public string? NazivKnjige { get; set; }
        public int BrojStrana { get; set; }
        public string?  ImeClana { get; set; }
        public DateTime DatumPozajmice { get; set; }
        public DateTime RokVracanja { get; set; }
        public Boolean Vracena { get; set; }

    }
}
