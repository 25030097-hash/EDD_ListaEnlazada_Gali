using ListaEnlazada;
MiListaEnlazada lista = new MiListaEnlazada();

lista.Llenar(10, 1, 100);
Console.WriteLine("Llenada:    " + lista);

bool ok = lista.Cambiar(0, 999);
Console.WriteLine("Cambiar(0, 999): " + ok);
Console.WriteLine("Despues:   " + lista);

ok = lista.Cambiar(50, 1);
Console.WriteLine("Cambiar(50, 1): " + ok + " (la posicion 50 no existe)");

Console.WriteLine();

MiListaEnlazada grande = new MiListaEnlazada();
grande.Llenar(500000, 1, 1000000);
Console.WriteLine("Lista grande creada con " + grande.Cantidad + " registros");