using ListaEnlazada;

MiListaEnlazada burbuja = new MiListaEnlazada();
burbuja.Agregar(8);
burbuja.Agregar(5);
burbuja.Agregar(1);
burbuja.Agregar(9);
Console.WriteLine("Burbuja antes:      " + burbuja);
long ns = burbuja.OrdenamientoBurbuja();
Console.WriteLine("Burbuja despues:   " + burbuja);
Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns));
Console.WriteLine();

MiListaEnlazada seleccion = new MiListaEnlazada();
seleccion.Agregar(15);
seleccion.Agregar(18);
seleccion.Agregar(20);
seleccion.Agregar(2);
Console.WriteLine("Seleccion antes:   " + seleccion);
ns = seleccion.OrdenamientoSeleccion();
Console.WriteLine("Seleccion despues: " + seleccion);
Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns));
Console.WriteLine();

MiListaEnlazada insercion = new MiListaEnlazada();
insercion.Agregar(9);
insercion.Agregar(4);
insercion.Agregar(7);
insercion.Agregar(3);
Console.WriteLine("Insercion antes:    " + insercion);
ns = insercion.OrdenamientoInsercion();
Console.WriteLine("Insercion despues:  " + insercion);
Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns));