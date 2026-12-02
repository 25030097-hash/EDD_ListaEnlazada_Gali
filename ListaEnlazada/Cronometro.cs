using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
namespace ListaEnlazada
{
    public static class Cronometro
    {
        public static long TicksANanosegundos(long ticks)
        {
            return (long)(ticks * (1000000000.0 / Stopwatch.Frequency));
        }
    

    public static string Formatear(long nanosegundos)
        {
            long minutos = nanosegundos / 60000000000;
            long segundos = (nanosegundos / 1000000000) % 60;
            long milisegundos = (nanosegundos / 1000000) % 1000;
            long nanos = nanosegundos % 1000000;

            return minutos + " min, " + segundos + " s, " + milisegundos + " ms, " + nanos + " ns"
                   + "  (total: " + nanosegundos + " ns)";

        }

    }


 }
