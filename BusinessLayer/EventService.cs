using DataLayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class EventService
    {

        private readonly EventRepository _repository;

        public EventService(EventRepository rep)
        {
            _repository = rep;
        }

        public bool Add(Event e)
        {
            Validate(e);
            return _repository.Insert(e);
        }
        public List<Event> GetAllEvents()
        {
            return _repository.GetAll();
        }


        public bool Delete(int idRental)
        {
            return _repository.Delete(idRental);
        }
      

        private void Validate(Event e)
        {
            if (string.IsNullOrWhiteSpace(e.Name))
                throw new ArgumentException("Name cannot be empty!");
            if (decimal.IsNegative(e.Price))
                throw new ArgumentException("Price must be greater or equal to 0!");
        }
    }
}
