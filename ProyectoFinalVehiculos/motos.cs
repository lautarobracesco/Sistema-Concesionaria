using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class motos:Vehiculos
    {
        private int cilindrada = 0;


        public motos() 
        {
          
        }

        public int Cilindrada { get { return this.cilindrada; } set { this.cilindrada = value; } }

        public motos(int id_vehiculo, string patente, long kilometros, int anios, string id_marca, string modelo, string id_segmento, string id_combustible, double precio_vta, string observaciones, string color, bool dispo, string disponibilidad, int cilindrada) : base(id_vehiculo, patente, kilometros, anios, id_marca, modelo, id_segmento, id_combustible, precio_vta, observaciones, color,dispo,disponibilidad)
        {
            this.Cilindrada = cilindrada;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"CILINDRADA: {this.Cilindrada}");
            
        }
    }
}
