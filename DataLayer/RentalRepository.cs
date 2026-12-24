using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class RentalRepository
    {
        const string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        public List<Rental> GetAll(){
            List<Rental> lista = new List<Rental>();
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Rentals";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Rental r = new Rental();
                    r.IdRental = sqlDataReader.GetInt32(0);
                    r.Customer = sqlDataReader.GetString(1);
                    r.CarModel = sqlDataReader.GetString(2);                    
                    r.StartDate = sqlDataReader.GetDateTime(3);
                    r.Days = sqlDataReader.GetInt32(4);
                    r.PricePerDay = sqlDataReader.GetDecimal(5);
                    lista.Add(r);
                }
            }
            return lista;
        }

        public bool Insert(Rental r) {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText =
                    "INSERT INTO Rentals(Customer, CarModel, StartDate, Days, " +
                    "PricePerDay) VALUES(@Customer, @CarModel, @StartDate, @Days, " +
                    "@PricePerDay)";
                sqlCommand.Parameters.AddWithValue("@Customer", r.Customer);
                sqlCommand.Parameters.AddWithValue("@CarModel", r.CarModel);
                sqlCommand.Parameters.AddWithValue("@StartDate", r.StartDate);
                sqlCommand.Parameters.AddWithValue("@Days", r.Days);
                sqlCommand.Parameters.AddWithValue("@PricePerDay", r.PricePerDay);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;

            }
        }

        public bool Delete(int idRental) {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Rentals WHERE IdRental=@x";
                sqlCommand.Parameters.AddWithValue("@x", idRental);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

    }
}
