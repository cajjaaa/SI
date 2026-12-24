using DataLayer;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class RentalService
    {
        private const int CustomerRole = 2;

        private readonly RentalRepository _repository;

        public RentalService(RentalRepository rep)
        {
            _repository = rep;
        }

        public bool Add(Rental r)
        {
            Validate(r);         
            return _repository.Insert(r);
        }
        public List<Rental> GetAllRentals()
        {
            return _repository.GetAll();
        }


        public bool Delete(int idRental)
        {
            return _repository.Delete(idRental);
        }

        public decimal CalculateTotal(Rental r)
        {
            decimal total = r.Days*r.PricePerDay;
            if (r.Days>=7) {
                total = (decimal)0.9 * total;
            }              
            return total;
        }

        public decimal CalculateRevenue(List<Rental> rentals)
        {
            decimal total = 0;
            foreach(Rental r in rentals)
            {
                total+=CalculateTotal(r);
            }
            return total;
        }


        private void Validate(Rental r)
        {
            if (string.IsNullOrWhiteSpace(r.Customer))
                throw new ArgumentException("Customer cannot be empty!");
            if (string.IsNullOrWhiteSpace(r.CarModel))
                throw new ArgumentException("Car Model cannot be empty!");
            if(r.Days<1)
                throw new ArgumentException("Days must be over 1!");
            if (r.PricePerDay<=0)
                throw new ArgumentException("Price Per Day must be greater than 0!");
        }

    }
}
