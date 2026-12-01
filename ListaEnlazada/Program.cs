using ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();

lista.Agregar(10);
lista.Agregar(20);
lista.Agregar(30);
Console.WriteLine(lista);

lista.Insertar(1, 15);
Console.WriteLine(lista);

lista.EliminarPorPosicion(0);
Console.WriteLine(lista);

lista.EliminarPorValor(30);
Console.WriteLine(lista);

Console.WriteLine("Cantidad: " + lista.Cantidad);

