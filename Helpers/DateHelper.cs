using System;

namespace ProyectoAnimales.Helpers
{
    public static class DateHelper
    {
        public static int CalcularEdad(DateOnly fechaNacimiento)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);
            int edad = hoy.Year - fechaNacimiento.Year;

            if (hoy.Month < fechaNacimiento.Month ||
                (hoy.Month == fechaNacimiento.Month && hoy.Day < fechaNacimiento.Day))
            {
                edad--;
            }

            return edad;
        }
    }
}
