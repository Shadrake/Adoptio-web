using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

public class TipoAnimalDAL
{
    private readonly string connectionString;

    public TipoAnimalDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<TipoAnimal> GetAll()
    {
        var lista = new List<TipoAnimal>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTipoAnimal, TipoAnimal FROM TipoAnimal";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new TipoAnimal
                {
                    IdTipoAnimal = (int)reader["IdTipoAnimal"],
                    TipoAnimal1 = reader["TipoAnimal"].ToString()
                });
            }
        }

        return lista;
    }

    public TipoAnimal GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTipoAnimal, TipoAnimal FROM TipoAnimal WHERE IdTipoAnimal = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new TipoAnimal
                {
                    IdTipoAnimal = (int)reader["IdTipoAnimal"],
                    TipoAnimal1 = reader["TipoAnimal"].ToString()
                };
            }
        }

        return null;
    }
}