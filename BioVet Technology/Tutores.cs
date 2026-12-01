using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BioVet_Technology
{
    public partial class Tutores
    {
        private int id;
        public int Id { get{ return id; } } //Impedimos que cambien el valor del id desde afuera, solo leemos el valor de la base de datos
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Mail { get; set; }
        public string Activo { get; set; }

        public override string ToString()
        {
            return $"{Nombre}"; // Formato que se muestra en el ListBox
        }

        // Si esto se trabaja con una cantidad extensa de registros puede traer problemas de rendimiento.
        private static Dictionary<int, Tutores> diccionario;
        public static Dictionary<int, Tutores> Diccionario
        {
            get
            {
                if (diccionario == null)
                {
                    LlenarDiccionario();
                }
                return diccionario;
            }
        }

        public static Tutores UltimoTutor()
        {
            return ObtenerUltimo();
        }

        public static int Buscar(string texto)
        {
            int indice = 0;
            int coincidencia = 0;

            foreach (Tutores tutor in Diccionario.Values)
            {
                if (tutor.Nombre.StartsWith(texto, StringComparison.OrdinalIgnoreCase))
                {
                    return indice; // Devuelve la posición exacta apenas encuentra uno que empiece igual
                }

                if (coincidencia == 0 && tutor.Nombre.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    coincidencia = indice; // Guarda el primero que lo contenga por si ninguno empieza igual
                }

                indice++;
            }

            return coincidencia;
        }
    }
}