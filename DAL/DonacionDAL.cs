using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;

namespace ProyectoAnimales.DAL
{
    public class DonacionDAL
    {
        private string connectionString;

        public DonacionDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public int InsertarDonacion(Donacion donacion)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Donaciones (FKIdUsuario, FKIdProtectora, CantidadDinero, Fecha, Anonima)
                    VALUES (@FKIdUsuario, @FKIdProtectora, @CantidadDinero, @Fecha, @Anonima);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FKIdUsuario", donacion.FkidUsuario);
                    cmd.Parameters.AddWithValue("@FKIdProtectora", donacion.FkidProtectora);
                    cmd.Parameters.AddWithValue("@CantidadDinero", donacion.CantidadDinero);
                    cmd.Parameters.AddWithValue("@Fecha", donacion.Fecha);
                    cmd.Parameters.AddWithValue("@Anonima", donacion.Anonima);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }
    }
}
