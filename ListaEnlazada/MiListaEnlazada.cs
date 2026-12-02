using System.Diagnostics;
using System.Text;

namespace ListaEnlazada
{
    public class MiListaEnlazada
    {
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        public bool EstaVacia
        {
            get { return _cantidad == 0; }
        }

        public int Cantidad
        {
            get { return _cantidad; }
        }

      
        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (_inicio == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

       
        public bool Insertar(int posicion, int valor)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;

            if (posicion == _cantidad)
            {
                Agregar(valor);
                return true;
            }

            Nodo nuevo = new Nodo(valor);
            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo actual = _inicio!;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente!;
                }
                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }

     
        public bool EliminarPorPosicion(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null)
                    _fin = null;
            }
            else
            {
                Nodo anterior = _inicio!;
                for (int i = 0; i < posicion - 1; i++)
                {
                    anterior = anterior.Siguiente!;
                }
                Nodo eliminado = anterior.Siguiente!;
                anterior.Siguiente = eliminado.Siguiente;
                if (eliminado == _fin)
                    _fin = anterior;
            }
            _cantidad--;
            return true;
        }

       
        public bool EliminarPorValor(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return EliminarPorPosicion(posicion);

                actual = actual.Siguiente;
                posicion++;
            }
            return false;
        }

       
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            Nodo actual = _inicio!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }
            actual.Dato = nuevoValor;
            return true;
        }

       
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            Random aleatorio = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                Agregar(aleatorio.Next(minimo, maximo + 1));
            }
        }

        
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;
            if (numero == 2)
                return true;
            if (numero % 2 == 0)
                return false;

            for (int i = 3; i * i <= numero; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }

        
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return pares;
        }

       
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return primos;
        }

       
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

      
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones, out long nanosegundos)
        {
            long inicioTiempo = Stopwatch.GetTimestamp();

            Nodo? actual = _inicio;
            int posicion = 0;
            int encontrado = -1;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                {
                    encontrado = posicion;
                    break;
                }
                actual = actual.Siguiente;
                posicion++;
            }

            long finTiempo = Stopwatch.GetTimestamp();
            nanosegundos = Cronometro.TicksANanosegundos(finTiempo - inicioTiempo);
            return encontrado;
        }

      
        public MiListaEnlazada BuscarTodos(int valor, out long nanosegundos)
        {
            long inicioTiempo = Stopwatch.GetTimestamp();

            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }

            long finTiempo = Stopwatch.GetTimestamp();
            nanosegundos = Cronometro.TicksANanosegundos(finTiempo - inicioTiempo);
            return posiciones;
        }

      
        public long OrdenamientoBurbuja()
        {
            long inicioTiempo = Stopwatch.GetTimestamp();

            if (_cantidad > 1)
            {
                bool huboCambio;
                Nodo? limite = null;

                do
                {
                    huboCambio = false;
                    Nodo actual = _inicio!;

                    while (actual.Siguiente != limite)
                    {
                        if (actual.Dato > actual.Siguiente!.Dato)
                        {
                            int temporal = actual.Dato;
                            actual.Dato = actual.Siguiente.Dato;
                            actual.Siguiente.Dato = temporal;
                            huboCambio = true;
                        }
                        actual = actual.Siguiente;
                    }
                    limite = actual;
                } while (huboCambio);
            }

            long finTiempo = Stopwatch.GetTimestamp();
            return Cronometro.TicksANanosegundos(finTiempo - inicioTiempo);
        }

        
        public long OrdenamientoSeleccion()
        {
            long inicioTiempo = Stopwatch.GetTimestamp();

            Nodo? actual = _inicio;
            while (actual != null && actual.Siguiente != null)
            {
                Nodo minimo = actual;
                Nodo? recorrido = actual.Siguiente;

                while (recorrido != null)
                {
                    if (recorrido.Dato < minimo.Dato)
                        minimo = recorrido;
                    recorrido = recorrido.Siguiente;
                }

                if (minimo != actual)
                {
                    int temporal = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temporal;
                }
                actual = actual.Siguiente;
            }

            long finTiempo = Stopwatch.GetTimestamp();
            return Cronometro.TicksANanosegundos(finTiempo - inicioTiempo);
        }

       
        public long OrdenamientoInsercion()
        {
            long inicioTiempo = Stopwatch.GetTimestamp();

            if (_cantidad > 1)
            {
                Nodo? ordenada = null;
                Nodo? actual = _inicio;

                while (actual != null)
                {
                    Nodo? siguiente = actual.Siguiente;

                    if (ordenada == null || actual.Dato < ordenada.Dato)
                    {
                        actual.Siguiente = ordenada;
                        ordenada = actual;
                    }
                    else
                    {
                        Nodo buscador = ordenada;
                        while (buscador.Siguiente != null && buscador.Siguiente.Dato <= actual.Dato)
                        {
                            buscador = buscador.Siguiente;
                        }
                        actual.Siguiente = buscador.Siguiente;
                        buscador.Siguiente = actual;
                    }
                    actual = siguiente;
                }

                _inicio = ordenada;

                Nodo ultimo = _inicio!;
                while (ultimo.Siguiente != null)
                {
                    ultimo = ultimo.Siguiente;
                }
                _fin = ultimo;
            }

            long finTiempo = Stopwatch.GetTimestamp();
            return Cronometro.TicksANanosegundos(finTiempo - inicioTiempo);
        }

        // 6. ToString
        public override string ToString()
        {
            if (_inicio == null)
                return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null)
                    sb.Append(" -> ");
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }
    }
}
