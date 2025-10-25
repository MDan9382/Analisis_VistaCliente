using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Analisis_VistaCliente
{
    public class DAO
    {
        MySqlConnection connection = new MySqlConnection(ConexionSQL.cadenaConexion);

        public Vehiculo BuscarVehiculo(string placa)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();
            try
            {
                connection.Open();
                string query = "SELECT v.Vehiculo_Placa AS Placa, m.Modelo_Nombre AS Modelo, m.Modelo_Marca AS Marca, m.Modelo_Año AS Año," +
                    " v.Vehiculo_FechaEntrada AS FechaEntrada, v.Vehiculo_FechaSalida AS FechaSalida, s.Servicio_Estado AS Estado," +
                    " s.Servicio_Tipo AS TipoServicio, s.Servicio_Inicio AS InicioServicio, s.Servicio_Fin AS FinServicio," +
                    " r.Repuesto_Nombre AS NombreRepuesto, r.Repuesto_Tipo AS TipoRepuesto, r.Repuesto_Precio AS PrecioRepuesto " +
                    "FROM tb_Vehiculo v INNER JOIN tb_Modelo m ON v.Modelo_Id = m.Modelo_Id INNER JOIN tb_Servicio s " +
                    "ON s.Vehiculo_Id = v.Vehiculo_Id INNER JOIN tb_Repuesto r ON s.Repuesto_Id = r.Repuesto_Id" +
                    " where v.Vehiculo_Placa = @placa ORDER BY v.Vehiculo_FechaEntrada DESC;";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@placa", placa);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Vehiculo vehiculo = new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        Modelo = reader["Modelo"].ToString(),
                        Año = Convert.ToDateTime(reader["Año"]),
                        Vehiculo_Ingreso = Convert.ToDateTime(reader["FechaEntrada"]),
                        Vehiculo_Salida = reader["FechaSalida"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FechaSalida"]) : null,
                        Estado = reader["Estado"].ToString(),
                        Servicio = reader["TipoServicio"].ToString(),
                        Servicio_Inicio = Convert.ToDateTime(reader["InicioServicio"]),
                        Servicio_Fin = reader["FinServicio"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FinServicio"]) : null,
                        Repuesto = reader["NombreRepuesto"].ToString(),
                        RepuestoTipo = reader["TipoRepuesto"].ToString(),
                        Repuesto_Precio = Convert.ToDecimal(reader["PrecioRepuesto"])
                    };
                    return vehiculo;
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                // Manejo de errores
                Console.WriteLine("Error al buscar el vehículo: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return vehiculos.FirstOrDefault();
        }
    }
}
