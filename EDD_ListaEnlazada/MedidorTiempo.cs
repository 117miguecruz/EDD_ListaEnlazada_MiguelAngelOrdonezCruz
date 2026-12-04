using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    // Clase auxiliar para convertir y mostrar tiempos de ejecución
    public static class MedidorTiempo
    {
        // Stopwatch a nanosegundos
        public static long ANanosegundos(long ticks)
        {
            return (long)(ticks * 1_000_000_000.0 / Stopwatch.Frequency);
        }

        // Tiempo en minutos, segundos, milisegundos y nanosegundos
        public static string Formatear(long nanosegundos)
        {
            double minutos = nanosegundos / 60_000_000_000.0;
            double segundos = nanosegundos / 1_000_000_000.0;
            double milisegundos = nanosegundos / 1_000_000.0;

            return $"{minutos:F8} min | {segundos:F6} s | {milisegundos:F3} ms | {nanosegundos:N0} ns";
        }
    }
}
