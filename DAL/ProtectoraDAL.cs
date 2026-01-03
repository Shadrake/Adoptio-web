using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;
using System.IO;

public class ProtectoraDAL
{
    private string connectionString;

    public ProtectoraDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public void RegistrarProtectora(Protectora protectora, byte[] logoBytes)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"INSERT INTO Protectora 
                (Nombre, Email, Direccion, CodigoPostal, Nif, NombrePresident, Telefono, Imagen, PasswordHash, PasswordSalt, FKIdProvincia) 
                VALUES 
                (@Nombre, @Email, @Direccion, @CodigoPostal, @Nif, @NombrePresident, @Telefono, @Imagen, @PasswordHash, @PasswordSalt, @FKIdProvincia)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", protectora.Nombre);
            cmd.Parameters.AddWithValue("@Email", protectora.Email);
            cmd.Parameters.AddWithValue("@Direccion", protectora.Direccion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CodigoPostal", protectora.CodigoPostal ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Nif", protectora.Nif);
            cmd.Parameters.Add("@NombrePresident", System.Data.SqlDbType.NVarChar, 200)
   .Value = (object)protectora.NombrePresident ?? DBNull.Value;
            cmd.Parameters.AddWithValue("@Telefono", protectora.Telefono);
            cmd.Parameters.AddWithValue("@Imagen", logoBytes ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PasswordHash", protectora.PasswordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", protectora.PasswordSalt);
            cmd.Parameters.AddWithValue("@FKIdProvincia", protectora.FKIdProvincia ?? (object)DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public Protectora ObtenerProtectoraPorEmail(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Protectora WHERE Email = @Email";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Protectora
                {
                    IdProtectora = (int)reader["IdProtectora"],
                    Nombre = reader["Nombre"].ToString(),
                    Email = reader["Email"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    Nif = reader["Nif"].ToString(),
                    NombrePresident = reader["NombrePresident"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"],
                    FKIdProvincia = reader["FKIdProvincia"] != DBNull.Value ? (int?)reader["FKIdProvincia"] : null,
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null
                };
            }

            return null;
        }
    }

    public List<Protectora> ObtenerTodasProtectoras()
    {
        List<Protectora> protectoras = new List<Protectora>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdProtectora, Nombre, Direccion, CodigoPostal, Nif, NombrePresident, Telefono, Imagen, Email, FKIdProvincia FROM Protectora ORDER BY Nombre";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                protectoras.Add(new Protectora
                {
                    IdProtectora = (int)reader["IdProtectora"],
                    Nombre = reader["Nombre"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    Nif = reader["Nif"].ToString(),
                    NombrePresident = reader["NombrePresident"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
                    Email = reader["Email"].ToString(),
                    FKIdProvincia = reader["FKIdProvincia"] != DBNull.Value ? (int?)reader["FKIdProvincia"] : null
                });
            }
        }

        return protectoras;
    }

    public Protectora ObtenerProtectoraPorId(int idProtectora)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Protectora WHERE IdProtectora = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", idProtectora);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Protectora
                {
                    IdProtectora = (int)reader["IdProtectora"],
                    Nombre = reader["Nombre"].ToString(),
                    Email = reader["Email"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    Nif = reader["Nif"].ToString(),
                    NombrePresident = reader["NombrePresident"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : null,
                    LinkWeb = reader["LinkWeb"] != DBNull.Value ? reader["LinkWeb"].ToString() : null,
                    LinkContacto = reader["LinkContacto"] != DBNull.Value ? reader["LinkContacto"].ToString() : null,
                    NumeroBancario = reader["NumeroBancario"] != DBNull.Value ? reader["NumeroBancario"].ToString() : null,
                    FKIdProvincia = reader["FKIdProvincia"] != DBNull.Value ? (int?)reader["FKIdProvincia"] : null,
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
                    PasswordHash = (byte[])reader["PasswordHash"],
                    PasswordSalt = (byte[])reader["PasswordSalt"]
                };
            }
        }

        return null;
    }

    public List<(int IdProvincia, string NombreProvincia)> ObtenerProvincias()
    {
        List<(int, string)> provincias = new List<(int, string)>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdProvincia, NombreProvincia FROM Provincia ORDER BY NombreProvincia";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                provincias.Add(((int)reader["IdProvincia"], reader["NombreProvincia"].ToString()));
            }
        }

        return provincias;
    }

    public List<Protectora> FiltrarProtectoras(int? idProvincia)
    {
        List<Protectora> protectoras = new List<Protectora>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"SELECT IdProtectora, Nombre, Direccion, CodigoPostal, Nif, 
                        NombrePresident, Telefono, Imagen, Email, FKIdProvincia 
                        FROM Protectora 
                        WHERE (@IdProvincia IS NULL OR FKIdProvincia = @IdProvincia)
                        ORDER BY Nombre";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdProvincia", idProvincia ?? (object)DBNull.Value);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                protectoras.Add(new Protectora
                {
                    IdProtectora = (int)reader["IdProtectora"],
                    Nombre = reader["Nombre"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    Nif = reader["Nif"].ToString(),
                    NombrePresident = reader["NombrePresident"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
                    Email = reader["Email"].ToString(),
                    FKIdProvincia = reader["FKIdProvincia"] != DBNull.Value ? (int?)reader["FKIdProvincia"] : null
                });
            }
        }

        return protectoras;
    }

    public List<Animal> ObtenerAnimalesPorProtectora(int idProtectora)
    {
        List<Animal> animales = new List<Animal>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"SELECT IdAnimal, Nombre, Imagen, FechaNacimiento, 
                        FKIdProtectora, Adoptado
                        FROM Animal 
                        WHERE FKIdProtectora = @IdProtectora
                        ORDER BY Nombre";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdProtectora", idProtectora);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                DateOnly? fechaNacimiento = null;
                if (reader["FechaNacimiento"] != DBNull.Value)
                {
                    var fecha = (DateTime)reader["FechaNacimiento"];
                    fechaNacimiento = DateOnly.FromDateTime(fecha);
                }

                animales.Add(new Animal
                {
                    IdAnimal = (int)reader["IdAnimal"],
                    Nombre = reader["Nombre"]?.ToString(),
                    Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
                    FechaNacimiento = fechaNacimiento,
                    FkidProtectora = reader["FKIdProtectora"] != DBNull.Value
                        ? (int?)reader["FKIdProtectora"]
                        : null,
                    Adoptado = reader["Adoptado"] != DBNull.Value
                        ? (bool?)reader["Adoptado"]
                        : null
                });
            }
        }

        return animales;
    }

    public (Protectora protectora, string nombreProvincia) ObtenerProtectoraConProvincia(int idProtectora)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
            SELECT p.*, prov.NombreProvincia
            FROM Protectora p
            LEFT JOIN Provincia prov ON p.FKIdProvincia = prov.IdProvincia
            WHERE p.IdProtectora = @Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", idProtectora);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                var protectora = new Protectora
                {
                    IdProtectora = (int)reader["IdProtectora"],
                    Nombre = reader["Nombre"].ToString(),
                    Email = reader["Email"].ToString(),
                    Direccion = reader["Direccion"] != DBNull.Value ? reader["Direccion"].ToString() : null,
                    CodigoPostal = reader["CodigoPostal"] != DBNull.Value ? reader["CodigoPostal"].ToString() : null,
                    Nif = reader["Nif"].ToString(),
                    NombrePresident = reader["NombrePresident"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    FKIdProvincia = reader["FKIdProvincia"] != DBNull.Value ? (int?)reader["FKIdProvincia"] : null
                };

                var nombreProvincia = reader["NombreProvincia"] != DBNull.Value ? reader["NombreProvincia"].ToString() : "No especificada";

                return (protectora, nombreProvincia);
            }
        }

        return (null, null);
    }

    public void ActualizarProtectora(Protectora protectora)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
            UPDATE Protectora 
            SET Nombre = @Nombre,
                Email = @Email,
                Direccion = @Direccion,
                CodigoPostal = @CodigoPostal,
                Nif = @Nif,
                NombrePresident = @NombrePresident,
                Telefono = @Telefono,
                Descripcion = @Descripcion,
                LinkWeb = @LinkWeb,
                LinkContacto = @LinkContacto,
                NumeroBancario = @NumeroBancario,
                FKIdProvincia = @FKIdProvincia,
                Imagen = @Imagen
            WHERE IdProtectora = @IdProtectora";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdProtectora", protectora.IdProtectora);
            cmd.Parameters.AddWithValue("@Nombre", protectora.Nombre);
            cmd.Parameters.AddWithValue("@Email", protectora.Email);
            cmd.Parameters.AddWithValue("@Direccion", protectora.Direccion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CodigoPostal", protectora.CodigoPostal ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Nif", protectora.Nif);
            cmd.Parameters.AddWithValue("@NombrePresident", protectora.NombrePresident ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Telefono", protectora.Telefono);
            cmd.Parameters.AddWithValue("@Descripcion", protectora.Descripcion ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@LinkWeb", protectora.LinkWeb ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@LinkContacto", protectora.LinkContacto ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@NumeroBancario", protectora.NumeroBancario ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FKIdProvincia", protectora.FKIdProvincia ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Imagen", protectora.Imagen ?? (object)DBNull.Value);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void ActualizarContrasenaProtectora(int idProtectora, byte[] passwordHash, byte[] passwordSalt)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
            UPDATE Protectora 
            SET PasswordHash = @PasswordHash,
                PasswordSalt = @PasswordSalt
            WHERE IdProtectora = @IdProtectora";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdProtectora", idProtectora);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
            cmd.Parameters.AddWithValue("@PasswordSalt", passwordSalt);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

}
