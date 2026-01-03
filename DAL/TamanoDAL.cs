using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

public class TamanoDAL
{
    private readonly string connectionString;

    public TamanoDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Tamano> GetAll()
    {
        var lista = new List<Tamano>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTamano, Tamano FROM Tamano";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Tamano
                {
                    IdTamano = (int)reader["IdTamano"],
                    Tamano1 = reader["Tamano"].ToString()
                });
            }
        }

        return lista;
    }

    public Tamano GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTamano, Tamano FROM Tamano WHERE IdTamano = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Tamano
                {
                    IdTamano = (int)reader["IdTamano"],
                    Tamano1 = reader["Tamano"].ToString()
                };
            }
        }

        return null;
    }
}