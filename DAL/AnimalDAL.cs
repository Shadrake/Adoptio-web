using Microsoft.Data.SqlClient;
using ProyectoAnimales.Models;
using System;
using System.Collections.Generic;
using System.Data;

public class AnimalDAL
{
    private string connectionString;

    public AnimalDAL(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Animal> GetAll()
    {
        List<Animal> lista = new List<Animal>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Animal";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapAnimal(reader));
            }
        }

        return lista;
    }

    public Animal GetById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Animal WHERE IdAnimal = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return MapAnimal(reader);
            }
        }

        return null;
    }

    public int Insert(Animal animal)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
    INSERT INTO Animal (FkidProtectora, FkidTipoAnimal, FkidSexo, FkidTamano, FkidEstadoSaludAnimal, 
                        ChipIdentificacion, Imagen, Nombre, FechaNacimiento, FechaLlegadaAprotectora, 
                        Adoptado, OtraInfo, AptitudNinos, AptitudOtrosAnimales, TextoAdoptado)
    VALUES (@FkidProtectora, @FkidTipoAnimal, @FkidSexo, @FkidTamano, @FkidEstadoSaludAnimal, 
            @ChipIdentificacion, @Imagen, @Nombre, @FechaNacimiento, @FechaLlegadaAprotectora, 
            @Adoptado, @OtraInfo, @AptitudNinos, @AptitudOtrosAnimales, @TextoAdoptado);
    SELECT CAST(SCOPE_IDENTITY() as int);";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@FkidProtectora", (object)animal.FkidProtectora ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidTipoAnimal", (object)animal.FkidTipoAnimal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidSexo", (object)animal.FkidSexo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidTamano", (object)animal.FkidTamano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidEstadoSaludAnimal", (object)animal.FkidEstadoSaludAnimal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ChipIdentificacion", (object)animal.ChipIdentificacion ?? DBNull.Value);

            if (animal.Imagen != null)
            {
                cmd.Parameters.AddWithValue("@Imagen", animal.Imagen);
            }
            else
            {
                cmd.Parameters.Add("@Imagen", SqlDbType.VarBinary).Value = DBNull.Value;
            }

            cmd.Parameters.AddWithValue("@Nombre", (object)animal.Nombre ?? DBNull.Value);

            DateTime? fechaNac = animal.FechaNacimiento.HasValue ? animal.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue) : null;
            cmd.Parameters.AddWithValue("@FechaNacimiento", (object)fechaNac ?? DBNull.Value);

            DateTime? fechaLlegada = animal.FechaLlegadaAprotectora.HasValue ? animal.FechaLlegadaAprotectora.Value.ToDateTime(TimeOnly.MinValue) : null;
            cmd.Parameters.AddWithValue("@FechaLlegadaAprotectora", (object)fechaLlegada ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Adoptado", (object)animal.Adoptado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OtraInfo", (object)animal.OtraInfo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AptitudNinos", (object)animal.AptitudNinos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AptitudOtrosAnimales", (object)animal.AptitudOtrosAnimales ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TextoAdoptado", (object)animal.TextoAdoptado ?? DBNull.Value);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }

    public List<(int IdTipoAnimal, string TipoAnimal)> ObtenerTiposAnimal()
    {
        List<(int, string)> tipos = new List<(int, string)>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTipoAnimal, TipoAnimal FROM TipoAnimal ORDER BY TipoAnimal";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tipos.Add(((int)reader["IdTipoAnimal"], reader["TipoAnimal"].ToString()));
            }
        }

        return tipos;
    }

    public List<(int IdTamano, string Tamano)> ObtenerTamanos()
    {
        List<(int, string)> tamanos = new List<(int, string)>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdTamano, Tamano FROM Tamano ORDER BY IdTamano";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tamanos.Add(((int)reader["IdTamano"], reader["Tamano"].ToString()));
            }
        }

        return tamanos;
    }

    public List<(int IdSexo, string Sexo)> ObtenerSexos()
    {
        List<(int, string)> sexos = new List<(int, string)>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdSexo, Sexo FROM Sexo ORDER BY IdSexo";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                sexos.Add(((int)reader["IdSexo"], reader["Sexo"].ToString()));
            }
        }

        return sexos;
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

    public List<Animal> FiltrarAnimales(int? idTipoAnimal, int? idTamano, int? idSexo, int? idProvincia, string rangoEdad, int? idEstadoSalud)
    {
        List<Animal> animales = new List<Animal>();

        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT a.* 
                    FROM Animal a
                    LEFT JOIN Protectora p ON a.FKIdProtectora = p.IdProtectora
                    WHERE 1=1";

                if (idTipoAnimal.HasValue)
                {
                    query += " AND a.FKIdTipoAnimal = @IdTipoAnimal";
                }

                if (idTamano.HasValue)
                {
                    query += " AND a.FKIdTamano = @IdTamano";
                }

                if (idSexo.HasValue)
                {
                    query += " AND a.FKIdSexo = @IdSexo";
                }

                if (idProvincia.HasValue)
                {
                    query += " AND p.FKIdProvincia = @IdProvincia";
                }

                if (idEstadoSalud.HasValue)
                {
                    query += " AND a.FKIdEstadoSaludAnimal = @IdEstadoSalud";
                }

                if (!string.IsNullOrEmpty(rangoEdad))
                {
                    if (rangoEdad == "0-1")
                    {
                        query += " AND a.FechaNacimiento >= DATEADD(YEAR, -1, GETDATE())";
                    }
                    else if (rangoEdad == "1-8")
                    {
                        query += " AND a.FechaNacimiento < DATEADD(YEAR, -1, GETDATE()) AND a.FechaNacimiento >= DATEADD(YEAR, -8, GETDATE())";
                    }
                    else if (rangoEdad == "8+")
                    {
                        query += " AND a.FechaNacimiento < DATEADD(YEAR, -8, GETDATE())";
                    }
                }

                query += " ORDER BY a.Nombre";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (idTipoAnimal.HasValue)
                {
                    cmd.Parameters.AddWithValue("@IdTipoAnimal", idTipoAnimal.Value);
                }

                if (idTamano.HasValue)
                {
                    cmd.Parameters.AddWithValue("@IdTamano", idTamano.Value);
                }

                if (idSexo.HasValue)
                {
                    cmd.Parameters.AddWithValue("@IdSexo", idSexo.Value);
                }

                if (idProvincia.HasValue)
                {
                    cmd.Parameters.AddWithValue("@IdProvincia", idProvincia.Value);
                }

                if (idEstadoSalud.HasValue)
                {
                    cmd.Parameters.AddWithValue("@IdEstadoSalud", idEstadoSalud.Value);
                }

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    animales.Add(MapAnimal(reader));
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error en FiltrarAnimales: {ex.Message}");
            throw;
        }

        return animales;
    }

    public List<Animal> ObtenerAnimalesDisponibles()
    {
        List<Animal> animales = new List<Animal>();

        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Animal ORDER BY Nombre";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    animales.Add(MapAnimal(reader));
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error en ObtenerAnimalesDisponibles: {ex.Message}");
            throw;
        }

        return animales;
    }

    public (Animal animal, string tipoAnimal, string sexo, string tamano, string estadoSalud) ObtenerDetallesCompletos(int idAnimal)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT a.*, 
                       t.TipoAnimal,
                       s.Sexo,
                       tam.Tamano,
                       es.EstadoSalud
                FROM Animal a
                LEFT JOIN TipoAnimal t ON a.FKIdTipoAnimal = t.IdTipoAnimal
                LEFT JOIN Sexo s ON a.FKIdSexo = s.IdSexo
                LEFT JOIN Tamano tam ON a.FKIdTamano = tam.IdTamano
                LEFT JOIN EstadoSalud es ON a.FKIdEstadoSaludAnimal = es.IdEstadoSalud
                WHERE a.IdAnimal = @Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", idAnimal);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                var animal = MapAnimal(reader);
                var tipoAnimal = reader["TipoAnimal"] != DBNull.Value ? reader["TipoAnimal"].ToString() : "No especificado";
                var sexo = reader["Sexo"] != DBNull.Value ? reader["Sexo"].ToString() : "No especificado";
                var tamano = reader["Tamano"] != DBNull.Value ? reader["Tamano"].ToString() : "No especificado";
                var estadoSalud = reader["EstadoSalud"] != DBNull.Value ? reader["EstadoSalud"].ToString() : "No especificado";

                return (animal, tipoAnimal, sexo, tamano, estadoSalud);
            }
        }

        return (null, null, null, null, null);
    }

    public List<Animal> ObtenerOtrosAnimalesMismaProtectora(int idAnimal, int? idProtectora, int cantidad = 8)
    {
        List<Animal> animales = new List<Animal>();

        if (!idProtectora.HasValue)
            return animales;

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT TOP (@Cantidad) * 
                FROM Animal 
                WHERE FKIdProtectora = @IdProtectora 
                AND IdAnimal != @IdAnimal
                AND (Adoptado = 0 OR Adoptado IS NULL)
                ORDER BY NEWID()";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Cantidad", cantidad);
            cmd.Parameters.AddWithValue("@IdProtectora", idProtectora.Value);
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                animales.Add(MapAnimal(reader));
            }
        }

        return animales;
    }

    private Animal MapAnimal(SqlDataReader reader)
    {
        return new Animal
        {
            IdAnimal = (int)reader["IdAnimal"],
            FkidProtectora = reader["FkidProtectora"] != DBNull.Value ? (int?)reader["FkidProtectora"] : null,
            FkidTipoAnimal = reader["FkidTipoAnimal"] != DBNull.Value ? (int?)reader["FkidTipoAnimal"] : null,
            FkidSexo = reader["FkidSexo"] != DBNull.Value ? (int?)reader["FkidSexo"] : null,
            FkidTamano = reader["FkidTamano"] != DBNull.Value ? (int?)reader["FkidTamano"] : null,
            FkidEstadoSaludAnimal = reader["FkidEstadoSaludAnimal"] != DBNull.Value ? (int?)reader["FkidEstadoSaludAnimal"] : null,
            ChipIdentificacion = reader["ChipIdentificacion"] != DBNull.Value ? reader["ChipIdentificacion"].ToString() : null,
            Imagen = reader["Imagen"] != DBNull.Value ? (byte[])reader["Imagen"] : null,
            Nombre = reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() : null,
            FechaNacimiento = reader["FechaNacimiento"] != DBNull.Value ? DateOnly.FromDateTime((DateTime)reader["FechaNacimiento"]) : null,
            FechaLlegadaAprotectora = reader["FechaLlegadaAprotectora"] != DBNull.Value ? DateOnly.FromDateTime((DateTime)reader["FechaLlegadaAprotectora"]) : null,
            Adoptado = reader["Adoptado"] != DBNull.Value ? (bool?)reader["Adoptado"] : null,
            OtraInfo = reader["OtraInfo"] != DBNull.Value ? reader["OtraInfo"].ToString() : null,
            AptitudNinos = reader["AptitudNinos"] != DBNull.Value ? (bool?)reader["AptitudNinos"] : null,
            AptitudOtrosAnimales = reader["AptitudOtrosAnimales"] != DBNull.Value ? (bool?)reader["AptitudOtrosAnimales"] : null,
            TextoAdoptado = reader["TextoAdoptado"] != DBNull.Value ? reader["TextoAdoptado"].ToString() : null
        };
    }

    public string ObtenerDireccionProtectoraPorAnimal(int idAnimal)
    {
        const string query = @"
                SELECT p.Direccion
                FROM Protectora p
                INNER JOIN Animal a ON p.IdProtectora = a.FKIdProtectora
                WHERE a.IdAnimal = @IdAnimal";

        using (var conn = new SqlConnection(connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);
            conn.Open();
            var resultado = cmd.ExecuteScalar();
            return resultado != null && resultado != DBNull.Value ? resultado.ToString() : null;
        }
    }

    public string ObtenerCodigoPostalProtectoraPorAnimal(int idAnimal)
    {
        const string query = @"
                SELECT p.CodigoPostal
                FROM Protectora p
                INNER JOIN Animal a ON p.IdProtectora = a.FKIdProtectora
                WHERE a.IdAnimal = @IdAnimal";

        using (var conn = new SqlConnection(connectionString))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);
            conn.Open();
            var resultado = cmd.ExecuteScalar();
            return resultado != null && resultado != DBNull.Value ? resultado.ToString() : null;
        }
    }

    public List<(int IdEstadoSalud, string EstadoSalud)> ObtenerEstadosSalud()
    {
        List<(int, string)> estados = new List<(int, string)>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT IdEstadoSalud, EstadoSalud FROM EstadoSalud ORDER BY IdEstadoSalud";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                estados.Add(((int)reader["IdEstadoSalud"], reader["EstadoSalud"].ToString()));
            }
        }

        return estados;
    }

    public void ActualizarAnimal(Animal animal)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
        UPDATE Animal 
        SET FkidProtectora = @FkidProtectora,
            FkidTipoAnimal = @FkidTipoAnimal,
            FkidSexo = @FkidSexo,
            FkidTamano = @FkidTamano,
            FkidEstadoSaludAnimal = @FkidEstadoSaludAnimal,
            ChipIdentificacion = @ChipIdentificacion,
            Nombre = @Nombre,
            FechaNacimiento = @FechaNacimiento,
            FechaLlegadaAprotectora = @FechaLlegadaAprotectora,
            Adoptado = @Adoptado,
            OtraInfo = @OtraInfo,
            AptitudNinos = @AptitudNinos,
            AptitudOtrosAnimales = @AptitudOtrosAnimales,
            TextoAdoptado = @TextoAdoptado";

            if (animal.Imagen != null)
            {
                query += ", Imagen = @Imagen";
            }

            query += " WHERE IdAnimal = @IdAnimal";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdAnimal", animal.IdAnimal);
            cmd.Parameters.AddWithValue("@FkidProtectora", (object)animal.FkidProtectora ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidTipoAnimal", (object)animal.FkidTipoAnimal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidSexo", (object)animal.FkidSexo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidTamano", (object)animal.FkidTamano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FkidEstadoSaludAnimal", (object)animal.FkidEstadoSaludAnimal ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ChipIdentificacion", (object)animal.ChipIdentificacion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Nombre", (object)animal.Nombre ?? DBNull.Value);

            DateTime? fechaNac = animal.FechaNacimiento.HasValue
                ? animal.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue)
                : null;
            cmd.Parameters.AddWithValue("@FechaNacimiento", (object)fechaNac ?? DBNull.Value);

            DateTime? fechaLlegada = animal.FechaLlegadaAprotectora.HasValue
                ? animal.FechaLlegadaAprotectora.Value.ToDateTime(TimeOnly.MinValue)
                : null;
            cmd.Parameters.AddWithValue("@FechaLlegadaAprotectora", (object)fechaLlegada ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Adoptado", (object)animal.Adoptado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OtraInfo", (object)animal.OtraInfo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AptitudNinos", (object)animal.AptitudNinos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AptitudOtrosAnimales", (object)animal.AptitudOtrosAnimales ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TextoAdoptado", (object)animal.TextoAdoptado ?? DBNull.Value);

            if (animal.Imagen != null)
            {
                cmd.Parameters.AddWithValue("@Imagen", animal.Imagen);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void EliminarAnimal(int idAnimal)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "DELETE FROM Animal WHERE IdAnimal = @IdAnimal";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public List<Animal> ObtenerAnimalesUrgentes(int? cantidad = null)
    {
        List<Animal> animales = new List<Animal>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query;
            if (cantidad.HasValue && cantidad.Value > 0)
            {
                query = @"
                    SELECT TOP (@Cantidad) *
                    FROM Animal
                    WHERE FKIdEstadoSaludAnimal = 6
                      AND (Adoptado = 0 OR Adoptado IS NULL)
                    ORDER BY Nombre";
            }
            else
            {
                query = @"
                    SELECT *
                    FROM Animal
                    WHERE FKIdEstadoSaludAnimal = 6
                      AND (Adoptado = 0 OR Adoptado IS NULL)
                    ORDER BY Nombre";
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            if (cantidad.HasValue && cantidad.Value > 0)
            {
                cmd.Parameters.AddWithValue("@Cantidad", cantidad.Value);
            }

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                animales.Add(MapAnimal(reader));
            }
        }

        return animales;
    }

    public void ActualizarTextoAdoptado(int idAnimal, string textoAdoptado)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            const string query = "UPDATE Animal SET TextoAdoptado = @TextoAdoptado WHERE IdAnimal = @IdAnimal";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TextoAdoptado", (object)textoAdoptado ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IdAnimal", idAnimal);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    public List<Animal> ObtenerAnimalesAdoptadosConTexto()
    {
        List<Animal> animales = new List<Animal>();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
                SELECT *
                FROM Animal
                WHERE (Adoptado = 1)
                  AND TextoAdoptado IS NOT NULL
                ORDER BY FechaLlegadaAprotectora DESC, Nombre";

            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                animales.Add(MapAnimal(reader));
            }
        }

        return animales;
    }

    internal List<Animal> FiltrarAnimales(int? idTipoAnimal, int? idTamano, int? idSexo, int? idProvincia, string rangoEdad)
    {
        throw new NotImplementedException();
    }
}