using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

public class CcaaDAL
{
    private readonly string connectionString;

    public CcaaDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Ccaa> GetAll()
    {
        var list = new List<Ccaa>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdCcaa, NombreCcaa FROM Ccaa";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Ccaa
                {
                    IdCcaa = (int)reader["IdCcaa"],
                    NombreCcaa = reader["NombreCcaa"].ToString()
                });
            }
        }
        return list;
    }

    public Ccaa GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdCcaa, NombreCcaa FROM Ccaa WHERE IdCcaa = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Ccaa
                {
                    IdCcaa = (int)reader["IdCcaa"],
                    NombreCcaa = reader["NombreCcaa"].ToString()
                };
            }
        }
        return null;
    }
}