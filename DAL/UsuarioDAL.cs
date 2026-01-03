using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;

public class UsuarioDAL
{
    private string connectionString;

    public UsuarioDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public bool EmailExisteEnClientes(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT COUNT(*) FROM Usuario WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }

    public bool EmailExisteEnProtectoras(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT COUNT(*) FROM Protectora WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }

    public bool EmailExiste(string email)
    {
        return EmailExisteEnClientes(email) || EmailExisteEnProtectoras(email);
    }

    public void RegistrarCliente(Usuario usuario)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"INSERT INTO Usuario (Nombre, Apellidos, Telefono, Email, Direccion, CodigoPostal, FechaNacimiento, PasswordHash, PasswordSalt) 
                         VALUES (@Nombre, @Apellidos, @Telefono, @Email, @Direccion, @CodigoPostal, @FechaNacimiento, @PasswordHash, @PasswordSalt)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
            cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
            cmd.Parameters.AddWithValue("@Email", usuario.Email);
            cmd.Parameters.AddWithValue("@Direccion", usuario.Direccion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CodigoPostal", usuario.CodigoPostal ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento.HasValue ? (object)usuario.FechaNacimiento.Value : DBNull.Value);

            cmd.Parameters.AddWithValue("@PasswordHash", usuario.PasswordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", usuario.PasswordSalt);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public Usuario ObtenerUsuarioPorEmail(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Usuario WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Usuario
                {
                    IdUsuario = (int)reader["IdUsuario"],
                    Nombre = reader["Nombre"].ToString(),
                    Apellidos = reader["Apellidos"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Email = reader["Email"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,


                    FechaNacimiento = reader["FechaNacimiento"] != DBNull.Value
                        ? DateOnly.FromDateTime((DateTime)reader["FechaNacimiento"])
                        : (DateOnly?)null,

                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"]
                };
            }

            return null;
        }
    }

public void ActualizarUsuario(Usuario usuario)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
            UPDATE Usuario 
            SET Nombre = @Nombre,
                Apellidos = @Apellidos,
                Telefono = @Telefono,
                Email = @Email,
                Direccion = @Direccion,
                CodigoPostal = @CodigoPostal,
                FechaNacimiento = @FechaNacimiento,
                Imagen = @Imagen
            WHERE IdUsuario = @IdUsuario";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@Apellidos", usuario.Apellidos);
            cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono);
            cmd.Parameters.AddWithValue("@Email", usuario.Email);
            cmd.Parameters.AddWithValue("@Direccion", usuario.Direccion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CodigoPostal", usuario.CodigoPostal ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento.HasValue ? (object)usuario.FechaNacimiento.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Imagen", usuario.Imagen ?? (object)DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void ActualizarContrasena(int idUsuario, byte[] passwordHash, byte[] passwordSalt)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
            UPDATE Usuario 
            SET PasswordHash = @PasswordHash,
                PasswordSalt = @PasswordSalt
            WHERE IdUsuario = @IdUsuario";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", passwordSalt);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public Usuario ObtenerUsuarioPorId(int idUsuario)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Usuario WHERE IdUsuario = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", idUsuario);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Usuario
                {
                    IdUsuario = (int)reader["IdUsuario"],
                    Nombre = reader["Nombre"].ToString(),
                    Apellidos = reader["Apellidos"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Email = reader["Email"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    FechaNacimiento = reader["FechaNacimiento"] != DBNull.Value
                        ? DateOnly.FromDateTime((DateTime)reader["FechaNacimiento"])
                        : (DateOnly?)null,
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"]
                };
            }
        }

        return null;
    }

}
