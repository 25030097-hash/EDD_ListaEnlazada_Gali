using ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();
lista.Agregar(10);
lista.Agregar(20);
lista.Agregar(10);
lista.Agregar(30);
lista.Agregar(10);

Console.WriteLine("Lista: " + lista);
Console.WriteLine();

int pos = lista.BusquedaSecuencial(30);
if (pos != -1)
    Console.WriteLine("Secuencial: el 30 esta en la posicion " + pos);
pos = lista.BusquedaSecuencial(99);
if (pos != -1)
    Console.WriteLine("Secuencial: el 99 está en la posición " + pos);
else
    Console.WriteLine("Secuencial: el 99 no fue encontrado");

Console.WriteLine();

pos = lista.BusquedaSecuencialMejorada(30, out int comparaciones, out long ns);
Console.WriteLine("Mejorada: posición " + pos + ", comparaciones: " + comparaciones);
Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns));

Console.WriteLine();

MiListaEnlazada todas = lista.BuscarTodos(10, out long ns2);
Console.WriteLine("BuscarTodos(10) - Posiciones: " + todas);
Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns2));

Console.ReadKey();