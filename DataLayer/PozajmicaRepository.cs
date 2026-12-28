using Entities;
using Microsoft.Data.SqlClient;
using System.Collections;

namespace DataLayer
{
    public class PozajmicaRepository
    {
        const string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BibliotekaDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

        public List<Pozajmica> GetAllPozajmice()
        {
            List<Pozajmica> lista = new List<Pozajmica>();
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Pozajmice";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Pozajmica p = new Pozajmica();
                    p.Id = sqlDataReader.GetInt32(0);
                    p.NazivKnjige = sqlDataReader.GetString(1);
                    p.BrojStrana = sqlDataReader.GetInt32(2);
                    p.ImeClana = sqlDataReader.GetString(3);
                    p.DatumPozajmice = sqlDataReader.GetDateTime(4);
                    p.RokVracanja = sqlDataReader.GetDateTime(5);
                    p.Vracena=sqlDataReader.GetBoolean(6);
                    lista.Add(p);
                }
            }
            return lista;
        }

        public List<Pozajmica> GetByClan(string imeClana)
        {
            List<Pozajmica> lista = new List<Pozajmica>();
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Pozajmice WHERE ImeClana=@ImeClana";
                sqlCommand.Parameters.AddWithValue("@ImeClana", imeClana);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                if (sqlDataReader.Read())
                {
                    Pozajmica p = new Pozajmica();
                    p = new Pozajmica();
                    p.Id = sqlDataReader.GetInt32(0);
                    p.NazivKnjige = sqlDataReader.GetString(1);
                    p.BrojStrana = sqlDataReader.GetInt32(2);
                    p.ImeClana = sqlDataReader.GetString(3);
                    p.DatumPozajmice = sqlDataReader.GetDateTime(4);
                    p.RokVracanja = sqlDataReader.GetDateTime(5);
                    p.Vracena = sqlDataReader.GetBoolean(6);
                    lista.Add(p);
                }
            }
            return lista;
        }

        public bool Delete(int idPozajmice)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Pozajmice WHERE Id=@x";
                sqlCommand.Parameters.AddWithValue("@x", idPozajmice);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }
    }
}
