using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

namespace ProyectoAnimales.DAL
{
    public class SexoDAL
    {
        private readonly string connectionString;

        public SexoDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<Sexo> ObtenerTodos()
        {
            var lista = new List<Sexo>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdSexo, Sexo FROM Sexo";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Sexo
                        {
                            IdSexo = (int)reader["IdSexo"],
                            Sexo1 = reader["Sexo"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public Sexo ObtenerPorId(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdSexo, Sexo FROM Sexo WHERE IdSexo = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Sexo
                        {
                            IdSexo = (int)reader["IdSexo"],
                            Sexo1 = reader["Sexo"].ToString()
                        };
                    }
                }
            }

            return null;
        }
        /***
        // Insertar nuevo sexo y devolver Id generado
        public int Insertar(Sexo sexo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Sexo (Sexo)
                                 VALUES (@Sexo);
                                 SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Sexo", sexo.Sexo1 ?? string.Empty);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
        ***/
        public void Actualizar(Sexo sexo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Sexo
                                 SET Sexo = @Sexo
                                 WHERE IdSexo = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Sexo", sexo.Sexo1 ?? string.Empty);
                cmd.Parameters.AddWithValue("@Id", sexo.IdSexo);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool HayAnimalesRelacionados(int idSexo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Animal WHERE FkidSexo = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", idSexo);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
        /***
        // Eliminar por id: lanza InvalidOperationException si hay dependencias
        public void Eliminar(int id)
        {
            if (HayAnimalesRelacionados(id))
                throw new InvalidOperationException("No se puede eliminar el sexo porque existen animales relacionados. Elimina o actualiza primero las filas dependientes.");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Sexo WHERE IdSexo = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }***/

        public bool ExistePorNombre(string nombre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Sexo WHERE Sexo = @Sexo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Sexo", nombre);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}
