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

            DataTable res = TraerTodos();

            foreach(DataRow fila in res.Rows)
            {
                Tutores helper = new Tutores();
                helper.id = Convert.ToInt32(fila["id_tutor"].ToString());
                helper.Nombre = Convert.ToString(fila["nombre"]);
                helper.Telefono = Convert.ToString(fila["telefono"]);
                helper.Mail = Convert.ToString(fila["mail"]);
                helper.Activo = Convert.ToString(fila["activo"]);

                diccionario.Add(helper.id, helper);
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
                ultimo.Activo = Convert.ToString(fila["activo"]);

                return ultimo;
            }

            return null;
        }

        public static void Guardar(Tutores obj)
        {
            string consulta = "INSERT INTO Tutor (nombre, telefono, mail, activo) VALUES (@nombre, @telefono, @mail, @activo)";

            List<SqliteParameter> parametros = new List<SqliteParameter>
           {
                new SqliteParameter("@nombre", obj.Nombre.ToUpper().Trim()),
                new SqliteParameter("@telefono", obj.Telefono.Trim()),
                new SqliteParameter("@mail", obj.Mail.Trim()),
                new SqliteParameter("@activo", obj.Activo)
           };

            GestorConexion.AlterarBD(consulta, parametros);
            LlenarDiccionario(); // Actualiza el diccionario después de guardar un nuevo registro

        }

        public static bool Modificar(int idTutor, string nombre, string telefono, string mail, string activo)
        {
            // Verifica el id del tutor y que el nombre no este vacio
            if (idTutor <= 0 || string.IsNullOrWhiteSpace(nombre))
                return false;

            // Consulta SQL y parametros que evitan inyecciones SQL
            string consulta = @"UPDATE Tutor SET nombre = @nombre, telefono = @telefono, mail = @mail, activo = @activo
            WHERE id_tutor = @id_tutor";

            // Crea una lista de parametros que seenvian junto con la consulta SQL
            List<SqliteParameter> parametros = new List<SqliteParameter>
            {
                new SqliteParameter("@id_tutor", idTutor),
                new SqliteParameter("@nombre", nombre.Trim().ToUpper()),
                new SqliteParameter("@telefono", telefono.Trim()),
                new SqliteParameter("@mail", mail.Trim()),
                new SqliteParameter("@activo", activo)
            };

            // Ejecuta la consulta SQL
            GestorConexion.AlterarBD(consulta, parametros);

            // Actualiza el diccionario
            LlenarDiccionario();

            return true;
        }
    }
}