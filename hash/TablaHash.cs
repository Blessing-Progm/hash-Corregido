using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hash
{
    internal class TablaHash
    {
        private List<Persona>[] tabla;
        private int tamaño;

        public TablaHash(int tamaño)
        {
            this.tamaño = tamaño;
            tabla = new List<Persona>[tamaño];
            for (int i = 0; i < tamaño; i++)
                tabla[i] = new List<Persona>();
        }

        private int Hash(string clave)
        {
            int suma = 0;
            foreach (char c in clave)
                suma += c;
            return suma % tamaño;
        }

        public void Insertar(Persona p)
        {
            int indice = Hash(p.Nombre);
            tabla[indice].Add(p);
        }

        public int Buscar(string nombre)
        {
            int indice = Hash(nombre);
            foreach (Persona p in tabla[indice])
            {
                if (p.Nombre == nombre)
                    return indice;
            }
            return -1;
        }

        public string Mostrar()
        {
            string resultado = "";
            for (int i = 0; i < tamaño; i++)
            {
                resultado += $"Índice {i}:\n";
                foreach (Persona p in tabla[i])
                    resultado += $"  - {p}\n";
            }
            return resultado;
        }
    }
}
