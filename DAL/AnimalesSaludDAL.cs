using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

public class AnimalesSaludDAL
{
    private string connectionString;

    public AnimalesSaludDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<AnimalesSalud> GetAll()
    {
        List<AnimalesSalud> lista = new List<AnimalesSalud>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM AnimalesSalud";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new AnimalesSalud
                {
                    IdAnimalesSalud = (int)reader["IdAnimalesSalud"],
                    FkidAnimal = reader["FkidAnimal"] != DBNull.Value ? (int?)reader["FkidAnimal"] : null,
                    FkidEstadoSalud = reader["FkidEstadoSalud"] != DBNull.Value ? (int?)reader["FkidEstadoSalud"] : null,
                    OtraInfo = reader["OtraInfo"] != DBNull.Value ? reader["OtraInfo"].ToString() : null
                });
            }
        }

        return lista;
    }

    public AnimalesSalud GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM AnimalesSalud WHERE IdAnimalesSalud = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new AnimalesSalud
                {
                    IdAnimalesSalud = (int)reader["IdAnimalesSalud"],
                    FkidAnimal = reader["FkidAnimal"] != DBNull.Value ? (int?)reader["FkidAnimal"] : null,
                    FkidEstadoSalud = reader["FkidEstadoSalud"] != DBNull.Value ? (int?)reader["FkidEstadoSalud"] : null,
                    OtraInfo = reader["OtraInfo"] != DBNull.Value ? reader["OtraInfo"].ToString() : null
                };
            }
        }

        return null;
    }

    public void Insert(AnimalesSalud asRecord)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"INSERT INTO AnimalesSalud (FkidAnimal, FkidEstadoSalud, OtraInfo)
                             VALUES (@FkidAnimal, @FkidEstadoSalud, @OtraInfo)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FkidAnimal", asRecord.FkidAnimal ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidEstadoSalud", asRecord.FkidEstadoSalud ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@OtraInfo", asRecord.OtraInfo ?? (object)DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Update(AnimalesSalud asRecord)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"UPDATE AnimalesSalud
                         SET FkidAnimal = @FkidAnimal,
                             FkidEstadoSalud = @FkidEstadoSalud,
                             OtraInfo = @OtraInfo
                         WHERE IdAnimalesSalud = @Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", asRecord.IdAnimalesSalud);
            cmd.Parameters.AddWithValue("@FkidAnimal", asRecord.FkidAnimal ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidEstadoSalud", asRecord.FkidEstadoSalud ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@OtraInfo", asRecord.OtraInfo ?? (object)DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}