using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Analisis_VistaCliente
{
    public class Vehiculo
    {
        //    public string Nombre { get; set; }
        //    public string apellido; { get; set; }
        public string Placa { get; set; }
        public DateTime Vehiculo_Ingreso { get; set; }
        public DateTime? Vehiculo_Salida { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public DateTime Año { get; set; }
        public string Estado { get; set; }
        public string Servicio { get; set; }
        public DateTime Servicio_Inicio { get; set; }
        public DateTime? Servicio_Fin { get; set; }
        public string Repuesto { get; set; }
        public string RepuestoTipo { get; set; }
        public decimal Repuesto_Precio { get; set; }

        public Vehiculo()
        {
            // Constructor por defecto
        }
        public Vehiculo(string placa, DateTime ingreso, string marca, string modelo, DateTime año, 
            string estado, string servicio, DateTime servicioInicio)
        {
            Placa = placa;
            Vehiculo_Ingreso = ingreso;
            Marca = marca;
            Modelo = modelo;
            Año = año;
            Estado = estado;
            Servicio = servicio;
            Servicio_Inicio = servicioInicio;
        }

        

    }
}
