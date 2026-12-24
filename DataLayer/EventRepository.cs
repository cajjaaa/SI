using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class EventRepository
    {
        const string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EventHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        public List<Event> GetAll()
        {
            List<Event> lista = new List<Event>();
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Events";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Event e = new Event();
                    e.IdEvent = sqlDataReader.GetInt32(0);
                    e.Name = sqlDataReader.GetString(1);
                    e.City = sqlDataReader.GetString(2);
                    e.EventDate = sqlDataReader.GetDateTime(3);
                    e.Capacity = sqlDataReader.GetInt32(4);
                    e.Price = sqlDataReader.GetDecimal(5);
                    lista.Add(e);
                }
            }
            return lista;
        }

        public bool Insert(Event e)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText =
                    "INSERT INTO Events(Name, City, EventDate, Capacity, " +
                    "Price) VALUES(@Name, @City, @EventDate, @Capacity, " +
                    "@Price)";
                sqlCommand.Parameters.AddWithValue("@Name", e.Name);
                sqlCommand.Parameters.AddWithValue("@City", e.City);
                sqlCommand.Parameters.AddWithValue("@EventDate", e.EventDate);
                sqlCommand.Parameters.AddWithValue("@Capacity", e.Capacity);
                sqlCommand.Parameters.AddWithValue("@Price", e.Price);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;

            }
        }

        public bool Delete(int idEvent)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Events WHERE IdEvent=@x";
                sqlCommand.Parameters.AddWithValue("@x", idEvent);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

    }
}
