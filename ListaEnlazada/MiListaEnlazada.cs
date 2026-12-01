using System;
using System.Collections.Generic;
using System.Text;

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



