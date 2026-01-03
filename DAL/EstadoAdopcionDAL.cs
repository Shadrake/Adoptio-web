using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

namespace ProyectoAnimales.DAL
{
    public class EstadoAdopcionDAL
    {
        private readonly string connectionString;

        public EstadoAdopcionDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<EstadoAdopcion> ObtenerTodos()
        {
            var lista = new List<EstadoAdopcion>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdEstadoAdopcion, Estado FROM EstadoAdopcion";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new EstadoAdopcion
                        {
                            IdEstadoAdopcion = (int)reader["IdEstadoAdopcion"],
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public EstadoAdopcion ObtenerPorId(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdEstadoAdopcion, Estado FROM EstadoAdopcion WHERE IdEstadoAdopcion = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new EstadoAdopcion
                        {
                            IdEstadoAdopcion = (int)reader["IdEstadoAdopcion"],
                            Estado = reader["Estado"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        /**
        // Insertar nuevo estado y devolver Id generado
        public int Insertar(EstadoAdopcion estado)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO EstadoAdopcion (Estado)
                                 VALUES (@Estado);
                                 SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", estado.Estado ?? string.Empty);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }
        **/

        public void Actualizar(EstadoAdopcion estado)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE EstadoAdopcion
                                 SET Estado = @Estado
                                 WHERE IdEstadoAdopcion = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", estado.Estado ?? string.Empty);
                cmd.Parameters.AddWithValue("@Id", estado.IdEstadoAdopcion);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /**
        // Eliminar por id
        public void Eliminar(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM EstadoAdopcion WHERE IdEstadoAdopcion = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }**/

        // Comprobar existencia por nombre de estado
        public bool ExistePorNombre(string nombre)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM EstadoAdopcion WHERE Estado = @Estado";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Estado", nombre);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}
