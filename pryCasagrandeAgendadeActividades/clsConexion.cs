using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryCasagrandeAgendadeActividades
{
    internal class clsConexion
    {
        string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\\..\\Base_de_Datos\\Database11.accdb";

        OleDbConnection coneccionBaseDatos;
        OleDbCommand comandoBaseDatos;
        OleDbDataReader lectorDataReader;

        public string nombreBaseDeDatos;

        public void ConectarBD()
        {
            try
            {
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);
                coneccionBaseDatos.Open();
                nombreBaseDeDatos = coneccionBaseDatos.DataSource;
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al conectar: " + error.Message);
            }
        }

        private OleDbCommand CrearComando(string consulta)
        {
            OleDbCommand cmd = new OleDbCommand(); // Crea un nuevo objeto OleDbCommand, que representa una instrucción SQL a ejecutar en la base de datos
            cmd.Connection = coneccionBaseDatos; // Le indica al comando a qué conexión pertenece (la conexión que ya está abierta en tu clase)
            cmd.CommandType = System.Data.CommandType.Text; // Define que el comando será una instrucción SQL de texto (no un procedimiento almacenado)
            cmd.CommandText = consulta; // Asigna la consulta SQL que se va a ejecutar (se recibe como parámetro)
            return cmd;// Devuelve el comando listo para usarse (por ejemplo ExecuteReader, ExecuteNonQuery, etc.)
        }
        public void AgregarABase(string Actividad, DateTime Fecha, string Observacion)
        {
            try
            {
                comandoBaseDatos = CrearComando( $"INSERT INTO Actividades (Asunto, Fecha, Observación) VALUES ('{Actividad}', '{Fecha}', '{Observacion}')");
                comandoBaseDatos.ExecuteNonQuery(); // Ejecuta el comando SQL en la base de datos cuando NO se espera un resultado (INSERT, UPDATE o DELETE)
                MessageBox.Show("Se agregó con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }
        public void AgregaraTabla(DataGridView Grilla)
        {
            try
            {
                comandoBaseDatos = CrearComando("SELECT * FROM Actividades");
                lectorDataReader = comandoBaseDatos.ExecuteReader();

                Grilla.Rows.Clear();
                while (lectorDataReader.Read())// Mientras haya registros para leer en la consulta...
                {
                    Grilla.Rows.Add( 
                        lectorDataReader["Asunto"].ToString(),// Toma el valor del campo "Asunto" de la fila actual y lo convierte a texto
                        lectorDataReader["Fecha"].ToString(),// Toma el valor del campo "Fecha" y lo convierte a texto
                        lectorDataReader["Observación"].ToString()// Toma el valor del campo "Observación" y lo convierte a texto
                    );
                }

                lectorDataReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la tabla: " + ex.Message);
            }
        }

        public void Eliminar(string asunto)
        {
            try
            {
                comandoBaseDatos = CrearComando($"DELETE FROM Actividades WHERE Asunto = '{asunto}'");
                comandoBaseDatos.ExecuteNonQuery();

                MessageBox.Show("Registro eliminado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }
    }

}
