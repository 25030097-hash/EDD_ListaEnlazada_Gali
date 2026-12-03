using System.Diagnostics;
using ListaEnlazada;

MiListaEnlazada lista = new MiListaEnlazada();
bool salir = false;

while (!salir)
{
    MostrarMenu(lista);
    int opcion = LeerEntero("Elige una opcion: ");
    Console.WriteLine();

    switch (opcion)
    {
        case 1: 
            lista.Agregar(LeerEntero("Valor a agregar: "));
            Console.WriteLine("Valor agregado.");
            break;

        case 2: 
            int posIns = LeerEntero("Posicion (empieza en 0): ");
            int valIns = LeerEntero("Valor a insertar: ");
            if (lista.Insertar(posIns, valIns))
                Console.WriteLine("Valor insertado.");
            else
                Console.WriteLine("Posicion invalida.");
            break;

        case 3: 
            Console.WriteLine("1) Eliminar por posicion");
            Console.WriteLine("2) Eliminar por valor");
            int tipo = LeerEntero("Elige: ");
            if (tipo == 1)
            {
                int posEli = LeerEntero("Posicion a eliminar: ");
                Console.WriteLine(lista.EliminarPorPosicion(posEli) ? "Elemento eliminado." : "Posicion invalida.");
            }
            else if (tipo == 2)
            {
                int valEli = LeerEntero("Valor a eliminar: ");
                Console.WriteLine(lista.EliminarPorValor(valEli) ? "Elemento eliminado." : "Valor no encontrado.");
            }
            else
            {
                Console.WriteLine("Opcion invalida.");
            }
            break;

        case 4: 
            int posCam = LeerEntero("Posicion a cambiar: ");
            int valCam = LeerEntero("Nuevo valor: ");
            Console.WriteLine(lista.Cambiar(posCam, valCam) ? "Valor cambiado." : "Posicion invalida.");
            break;

        case 5: 
            MostrarLista(lista);
            break;

        case 6: 
            int cantidad = LeerEntero("Cuantos numeros generar (ej. 500000): ");
            int minimo = LeerEntero("Valor minimo: ");
            int maximo = LeerEntero("Valor maximo: ");
            if (cantidad <= 0 || minimo > maximo)
            {
                Console.WriteLine("Datos invalidos.");
                break;
            }
            Console.Write("Vaciar la lista antes de llenar? (s/n): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() == "s")
                lista = new MiListaEnlazada();

            long t0 = Stopwatch.GetTimestamp();
            lista.Llenar(cantidad, minimo, maximo);
            long tLlenar = Cronometro.TicksANanosegundos(Stopwatch.GetTimestamp() - t0);
            Console.WriteLine("Lista llena. Total de registros: " + lista.Cantidad);
            Console.WriteLine("Tiempo: " + Cronometro.Formatear(tLlenar));
            break;

        case 7: 
            long t1 = Stopwatch.GetTimestamp();
            MiListaEnlazada pares = lista.ObtenerPares();
            long tPares = Cronometro.TicksANanosegundos(Stopwatch.GetTimestamp() - t1);
            Console.WriteLine("Cantidad de pares: " + pares.Cantidad);
            MostrarLista(pares);
            Console.WriteLine("Tiempo: " + Cronometro.Formatear(tPares));
            break;

        case 8: 
            long t2 = Stopwatch.GetTimestamp();
            MiListaEnlazada primos = lista.ObtenerPrimos();
            long tPrimos = Cronometro.TicksANanosegundos(Stopwatch.GetTimestamp() - t2);
            Console.WriteLine("Cantidad de primos: " + primos.Cantidad);
            MostrarLista(primos);
            Console.WriteLine("Tiempo: " + Cronometro.Formatear(tPrimos));
            break;

        case 9: 
            int buscado = LeerEntero("Valor a buscar: ");
            int pos = lista.BusquedaSecuencial(buscado);
            if (pos != -1)
                Console.WriteLine("El valor " + buscado + " esta en la posicion " + pos);
            else
                Console.WriteLine("El valor " + buscado + " no fue encontrado.");
            break;

        case 10:
            int buscado2 = LeerEntero("Valor a buscar: ");
            int pos2 = lista.BusquedaSecuencialMejorada(buscado2, out int comparaciones, out long ns);
            if (pos2 != -1)
                Console.WriteLine("El valor " + buscado2 + " esta en la posicion " + pos2);
            else
                Console.WriteLine("El valor " + buscado2 + " no fue encontrado.");
            Console.WriteLine("Comparaciones realizadas: " + comparaciones);
            Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns));
            break;

        case 11: 
            int buscado3 = LeerEntero("Valor a buscar: ");
            MiListaEnlazada posiciones = lista.BuscarTodos(buscado3, out long ns3);
            if (posiciones.EstaVacia)
                Console.WriteLine("El valor " + buscado3 + " no fue encontrado.");
            else
            {
                Console.WriteLine("Apariciones encontradas: " + posiciones.Cantidad);
                Console.Write("Posiciones: ");
                MostrarLista(posiciones);
            }
            Console.WriteLine("Tiempo: " + Cronometro.Formatear(ns3));
            break;

        case 12: 
            if (!ConfirmarOrdenamiento(lista)) break;
            MostrarAntes(lista);
            long nsB = lista.OrdenamientoBurbuja();
            MostrarDespues(lista);
            Console.WriteLine("Burbuja - Tiempo: " + Cronometro.Formatear(nsB));
            break;

        case 13: 
            if (!ConfirmarOrdenamiento(lista)) break;
            MostrarAntes(lista);
            long nsS = lista.OrdenamientoSeleccion();
            MostrarDespues(lista);
            Console.WriteLine("Seleccion - Tiempo: " + Cronometro.Formatear(nsS));
            break;

        case 14: 
            if (!ConfirmarOrdenamiento(lista)) break;
            MostrarAntes(lista);
            long nsI = lista.OrdenamientoInsercion();
            MostrarDespues(lista);
            Console.WriteLine("Insercion - Tiempo: " + Cronometro.Formatear(nsI));
            break;

        case 15:
            salir = true;
            Console.WriteLine("Hasta luego.");
            break;

        default:
            Console.WriteLine("Opcion invalida.");
            break;
    }

    if (!salir)
    {
        Console.WriteLine();
        Console.WriteLine("Presiona una tecla para continuar...");
        Console.ReadKey();
        Console.Clear();
    }
}


static void MostrarMenu(MiListaEnlazada lista)
{
    Console.WriteLine("===== LISTA ENLAZADA  (registros: " + lista.Cantidad + ") =====");
    Console.WriteLine(" 1. Agregar");
    Console.WriteLine(" 2. Insertar");
    Console.WriteLine(" 3. Eliminar");
    Console.WriteLine(" 4. Cambiar");
    Console.WriteLine(" 5. Mostrar Lista");
    Console.WriteLine(" 6. Llenar Aleatoriamente");
    Console.WriteLine(" 7. Obtener Pares");
    Console.WriteLine(" 8. Obtener Primos");
    Console.WriteLine(" 9. Busqueda Secuencial");
    Console.WriteLine("10. Busqueda Mejorada");
    Console.WriteLine("11. Buscar Todos");
    Console.WriteLine("12. Ordenamiento Burbuja");
    Console.WriteLine("13. Ordenamiento Seleccion");
    Console.WriteLine("14. Ordenamiento Insercion");
    Console.WriteLine("15. Salir");
    Console.WriteLine("=============================================");
}

static int LeerEntero(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine(), out int numero))
            return numero;
        Console.WriteLine("Escribe un numero entero valido.");
    }
}


static void MostrarLista(MiListaEnlazada lista)
{
    if (lista.Cantidad > 1000)
    {
        Console.Write("La lista tiene " + lista.Cantidad + " registros. Mostrarla completa? (s/n): ");
        if ((Console.ReadLine() ?? "").Trim().ToLower() != "s")
            return;
    }
    Console.WriteLine(lista);
}

static void MostrarAntes(MiListaEnlazada lista)
{
    if (lista.Cantidad <= 50)
        Console.WriteLine("Antes:   " + lista);
    else
        Console.WriteLine("Ordenando " + lista.Cantidad + " registros, espera...");
}

static void MostrarDespues(MiListaEnlazada lista)
{
    if (lista.Cantidad <= 50)
        Console.WriteLine("Despues: " + lista);
    else
        Console.WriteLine("Lista ordenada.");
}

static bool ConfirmarOrdenamiento(MiListaEnlazada lista)
{
    if (lista.EstaVacia)
    {
        Console.WriteLine("La lista esta vacia.");
        return false;
    }
    if (lista.Cantidad > 50000)
    {
        Console.WriteLine("ADVERTENCIA: con " + lista.Cantidad + " registros puede tardar varios minutos.");
        Console.Write("Continuar? (s/n): ");
        return (Console.ReadLine() ?? "").Trim().ToLower() == "s";
    }
    return true;
}