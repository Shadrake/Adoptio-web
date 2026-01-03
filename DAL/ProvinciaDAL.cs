using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

public class ProvinciaDAL
{
    private readonly string connectionString;

    public ProvinciaDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Provincium> GetAll()
    {
        var list = new List<Provincium>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdProvincia, NombreProvincia, FKIdCcaa FROM Provincia";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Provincium
                {
                    IdProvincia = (int)reader["IdProvincia"],
                    NombreProvincia = reader["NombreProvincia"].ToString(),
                    FkidCcaa = reader["FKIdCcaa"] != DBNull.Value ? (int?)reader["FKIdCcaa"] : null
                });
            }
        }
        return list;
    }

    public Provincium GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdProvincia, NombreProvincia, FKIdCcaa FROM Provincia WHERE IdProvincia = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Provincium
                {
                    IdProvincia = (int)reader["IdProvincia"],
                    NombreProvincia = reader["NombreProvincia"].ToString(),
                    FkidCcaa = reader["FKIdCcaa"] != DBNull.Value ? (int?)reader["FKIdCcaa"] : null
                };
            }
        }
        return null;
    }

    public List<Provincium> GetByCcaa(int idCcaa)
    {
        var list = new List<Provincium>();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdProvincia, NombreProvincia, FKIdCcaa FROM Provincia WHERE FKIdCcaa = @IdCcaa";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdCcaa", idCcaa);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Provincium
                {
                    IdProvincia = (int)reader["IdProvincia"],
                    NombreProvincia = reader["NombreProvincia"].ToString(),
                    FkidCcaa = reader["FKIdCcaa"] != DBNull.Value ? (int?)reader["FKIdCcaa"] : null
                });
            }
        }
        return list;
    }
}