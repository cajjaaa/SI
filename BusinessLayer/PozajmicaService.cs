using DataLayer;
using Entities;

namespace BusinessLayer
{
    public class PozajmicaService
    {
        private readonly PozajmicaRepository _repository;

        public PozajmicaService(PozajmicaRepository rep)
        {
            _repository = rep;
        }

        public List<Pozajmica> GetAllPozajmice()
        {
            return _repository.GetAllPozajmice();
        }
        public List<Pozajmica> GetAllPozajmiceSorted()
        {            
            return _repository.GetAllPozajmice().OrderByDescending(item => item.BrojStrana).ToList();
        }

        public double ProcenatVracenih(string imeClana)
        {
            int vracene = 0;
            List<Pozajmica> svePozajmiceClana = _repository.GetByClan(imeClana);
            int ukupno = svePozajmiceClana.Count;

            foreach(Pozajmica p in svePozajmiceClana)
            {
                if (p.Vracena)
                {
                    vracene++;
                }
            }
            return vracene/ukupno*100;
        }

        public bool Delete(Pozajmica p)
        {
            List<Pozajmica> svePozajmice = _repository.GetAllPozajmice();
                if (p.Vracena.Equals(false)) 
                   throw new ArgumentException("Pozajmica prvo mora biti vracena kako bi se obrisala!");                                                           
        
            return _repository.Delete(p.Id);
        }
    }
}
