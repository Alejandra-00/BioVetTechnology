using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace BioVet_Technology
{
    public partial class Tutores
    {
        public delegate void DDiccionarioActualizado();

        public static event DDiccionarioActualizado EdiccionarioActualizado;

        private static void LlenarDiccionario()
        {
            if (diccionario == null)
                diccionario = new Dictionary<int, Tutores>();

            diccionario.Clear();

            DataTable respuesta = TraerTodos();

            foreach(DataRow fila in respuesta.Rows)
            {
                Tutores tutor = new Tutores();
                tutor.id = Convert.ToInt32(fila["id_tutor"].ToString());
                tutor.Nombre = Convert.ToString(fila["nombre"]);
                tutor.Telefono = Convert.ToString(fila["telefono"]);
                tutor.Mail = Convert.ToString(fila["mail"]);
                tutor.Activo = Convert.ToBoolean(fila["activo"]);

                diccionario.Add(tutor.id, tutor);
            }

            if(EdiccionarioActualizado != null)
            {
                EdiccionarioActualizado.Invoke();
            }
        }

        private static DataTable TraerTodos()
        {
            // Trae todos los registros de la base de datos y los ordena alfabeticamente
            string consulta = "SELECT * FROM Tutor ORDER BY mail ASC";

            return GestorConexion.ConsultarBD(consulta, null);
        }

        private static Tutores ObtenerUltimo()
        {
            string consulta = "SELECT * FROM Tutor ORDER BY id_tutor DESC LIMIT 1";

            DataTable tabla = GestorConexion.ConsultarBD(consulta, null);

            if (tabla != null && tabla.Rows.Count > 0)
            {
                DataRow fila = tabla.Rows[0];
                Tutores ultimo = new Tutores();
                ultimo.id = Convert.ToInt32(fila["id_tutor"]);
                ultimo.Nombre = Convert.ToString(fila["nombre"]);
                ultimo.Telefono = Convert.ToString(fila["telefono"]);
                ultimo.Mail = Convert.ToString(fila["mail"]);
                ultimo.Activo = Convert.ToBoolean(fila["activo"]);

                return ultimo;
            }

            return null;
        }

        public static void Guardar(Tutores tutor)
        {
            string consulta = "INSERT INTO Tutor (nombre, telefono, mail, activo) VALUES (@nombre, @telefono, @mail, @activo)";

            List<SqliteParameter> parametros = new List<SqliteParameter> // creamos una lista de parametros
           {
                new SqliteParameter("@nombre", tutor.Nombre.ToUpper().Trim()), // Convierte el nombre a mayúsculas y elimina espacios al inicio y al final
                new SqliteParameter("@telefono", tutor.Telefono.Trim()),
                new SqliteParameter("@mail", tutor.Mail.Trim()),
                new SqliteParameter("@activo", tutor.Activo)
           };

            GestorConexion.AlterarBD(consulta, parametros);
            LlenarDiccionario(); // Actualiza el diccionario después de guardar un nuevo registro

        }

        public static void Modificar(Tutores tutor)
        {
            // Consulta SQL para modificar los datos del tutor
            string consulta = @"UPDATE Tutor SET nombre = @nombre, telefono = @telefono, mail = @mail, activo = @activo
            WHERE id_tutor = @id_tutor";

            // Crea una lista de parámetros utilizando las propiedades del objeto Tutores
            List<SqliteParameter> parametros = new List<SqliteParameter>
            {
                new SqliteParameter("@id_tutor", tutor.Id),
                new SqliteParameter("@nombre", tutor.Nombre.Trim().ToUpper()),
                new SqliteParameter("@telefono", tutor.Telefono.Trim()),
                new SqliteParameter("@mail", tutor.Mail.Trim()),
                new SqliteParameter("@activo", tutor.Activo)
            };

            // Ejecuta la consulta SQL
            GestorConexion.AlterarBD(consulta, parametros);

            // Actualiza el diccionario de tutores
            LlenarDiccionario();
        }
    }
}