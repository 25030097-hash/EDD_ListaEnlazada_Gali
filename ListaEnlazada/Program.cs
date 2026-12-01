using ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();

for (int i = 1; i <=10; i++)
    {
    lista.Agregar(i);
}

Console.WriteLine("Lista:      " + lista);
Console.WriteLine("Pares:      " + lista.ObtenerPares());
Console.WriteLine("Primos:     " + lista.ObtenerPrimos());
Console.WriteLine("EsPar(4):   " + lista.EsPar(4));
Console.WriteLine("EsPrimo(7): " + lista.EsPrimo(7));
Console.WriteLine("EsPrimo(1): " + lista.EsPrimo(1));