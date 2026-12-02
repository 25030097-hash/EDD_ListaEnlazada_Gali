using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
namespace ListaEnlazada
{
    internal class MiListaEnlazada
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

                _fin.Siguiente = nuevo;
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
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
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
    }
}



