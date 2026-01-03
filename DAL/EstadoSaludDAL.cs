using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;

namespace ProyectoAnimales.DAL
{
    public class EstadoSaludDAL
    {
        private readonly string connectionString;

        public EstadoSaludDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<EstadoSalud> ObtenerTodos()
        {
            var lista = new List<EstadoSalud>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdEstadoSalud, EstadoSalud FROM EstadoSalud";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new EstadoSalud
                        {
                            IdEstadoSalud = (int)reader["IdEstadoSalud"],
                            EstadoSalud1 = reader["EstadoSalud"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public EstadoSalud ObtenerPorId(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IdEstadoSalud, EstadoSalud FROM EstadoSalud WHERE IdEstadoSalud = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new EstadoSalud
                        {
                            IdEstadoSalud = (int)reader["IdEstadoSalud"],
                            EstadoSalud1 = reader["EstadoSalud"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        /**
        // Insertar nuevo estado y devolver Id generado
        public int Insertar(EstadoSalud estado)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO EstadoSalud (EstadoSalud)
                                 VALUES (@EstadoSalud);
                                 SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EstadoSalud", estado.EstadoSalud1 ?? string.Empty);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }**/

        // Actualizar estado existente
        public void Actualizar(EstadoSalud estado)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE EstadoSalud
                                 SET EstadoSalud = @EstadoSalud
                                 WHERE IdEstadoSalud = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EstadoSalud", estado.EstadoSalud1 ?? string.Empty);
                cmd.Parameters.AddWithValue("@Id", estado.IdEstadoSalud);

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
                string query = "DELETE FROM EstadoSalud WHERE IdEstadoSalud = @Id";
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
                string query = "SELECT COUNT(*) FROM EstadoSalud WHERE EstadoSalud = @EstadoSalud";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EstadoSalud", nombre);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}
