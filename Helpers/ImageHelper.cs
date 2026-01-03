using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoAnimales.Helpers
{
    public static class ImageHelper
    {
        private static readonly string[] PermittedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        private static readonly long MaxFileSize = 5 * 1024 * 1024; 

        public static async Task<string> GuardarImagenAnimal(IFormFile archivo, int idAnimal, string nombreArchivo, string webRootPath)
        {
            if (archivo == null || archivo.Length == 0)
                return null;

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !PermittedExtensions.Contains(extension))
            {
                throw new Exception("Formato de imagen no válido. Solo se permiten: jpg, jpeg, png, gif");
            }

            if (archivo.Length > MaxFileSize)
            {
                throw new Exception("La imagen es demasiado grande. Tamaño máximo: 5MB");
            }

            string carpetaDestino = Path.Combine(webRootPath, "images", "animales", idAnimal.ToString());

            if (!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            try
            {
                var archivosExistentes = Directory.GetFiles(carpetaDestino)
                    .Where(f => string.Equals(Path.GetFileNameWithoutExtension(f), nombreArchivo, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var a in archivosExistentes)
                {
                    File.Delete(a);
                }
            }
            catch
            {
            }

            string nombreCompleto = $"{nombreArchivo}{extension}";
            string rutaCompleta = Path.Combine(carpetaDestino, nombreCompleto);

            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            return nombreCompleto;
        }

        public static void EliminarImagen(string rutaRelativa, string webRootPath)
        {
            if (string.IsNullOrEmpty(rutaRelativa))
                return;

            string rutaCompleta = Path.Combine(webRootPath, rutaRelativa.TrimStart('~', '/'));

            if (File.Exists(rutaCompleta))
            {
                File.Delete(rutaCompleta);
            }
        }

        public static bool ExisteImagen(int idAnimal, string nombreArchivo, string webRootPath)
        {
            string carpeta = Path.Combine(webRootPath, "images", "animales", idAnimal.ToString());

            if (!Directory.Exists(carpeta))
                return false;

            var archivos = Directory.GetFiles(carpeta);
            return archivos.Any(f => Path.GetFileNameWithoutExtension(f) == nombreArchivo);
        }

        public static string ObtenerRutaImagenAnimal(int idAnimal, string nombreArchivo, string webRootPath)
        {
            string carpeta = Path.Combine(webRootPath, "images", "animales", idAnimal.ToString());

            if (!Directory.Exists(carpeta))
                return "/images/default/animal-default.jpg";

            var archivo = Directory.GetFiles(carpeta)
                .FirstOrDefault(f => Path.GetFileNameWithoutExtension(f) == nombreArchivo);

            if (archivo != null)
            {
                return $"/images/animales/{idAnimal}/{Path.GetFileName(archivo)}";
            }

            return "/images/default/animal-default.jpg";
        }
    }
}

