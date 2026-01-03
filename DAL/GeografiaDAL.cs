using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;
using System.IO;
public class GeografiaDAL
{
    private readonly string _connectionString;

    public GeografiaDAL(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Obtener todas las Comunidades Autónomas
    public List<Ccaa> ObtenerTodasCcaa()
    {
        var lista = new List<Ccaa>();

        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT IdCcaa, NombreCcaa FROM Ccaa ORDER BY NombreCcaa", conn);

                conn.Open();
                System.Diagnostics.Debug.WriteLine("Conexión abierta correctamente para Ccaa");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var Ccaa = new Ccaa
                    {
                        IdCcaa = (int)reader["IdCcaa"],
                        NombreCcaa = reader["NombreCcaa"].ToString()
                    };

                    System.Diagnostics.Debug.WriteLine($"Leyendo Ccaa: {Ccaa.IdCcaa} - {Ccaa.NombreCcaa}");
                    lista.Add(Ccaa);
                }

                System.Diagnostics.Debug.WriteLine($"Total Ccaa leídas: {lista.Count}");
            }
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR en ObtenerTodasCcaa: {ex.Message}");
            throw;
        }

        return lista;
    }

    // Obtener provincias por Ccaa
    public List<Provincia> ObtenerProvinciasPorCcaa(int idCcaa)
    {
        var lista = new List<Provincia>();

        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(
                    "SELECT IdProvincia, NombreProvincia, FKIdCcaa FROM Provincia WHERE FKIdCcaa = @idCcaa ORDER BY NombreProvincia",
                    conn);
                cmd.Parameters.AddWithValue("@idCcaa", idCcaa);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Provincia
                    {
                        IdProvincia = (int)reader["IdProvincia"],
                        NombreProvincia = reader["NombreProvincia"].ToString(),
                        FKIdCcaa = (int)reader["FKIdCcaa"]
                    });
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR en ObtenerProvinciasPorCcaa: {ex.Message}");
            throw;
        }

        return lista;
    }

    // Obtener todas las provincias
    public List<Provincia> ObtenerTodasProvincias()
    {
        var lista = new List<Provincia>();

        try
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("SELECT IdProvincia, NombreProvincia, FKIdCcaa FROM Provincia ORDER BY NombreProvincia", conn);

                conn.Open();
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Provincia
                    {
                        IdProvincia = (int)reader["IdProvincia"],
                        NombreProvincia = reader["NombreProvincia"].ToString(),
                        FKIdCcaa = (int)reader["FKIdCcaa"]
                    });
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR en ObtenerTodasProvincias: {ex.Message}");
            throw;
        }

        return lista;
    }
}

