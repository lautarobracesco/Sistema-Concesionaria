using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    class camiones:Vehiculos
    {
        private bool caja_carga = false;
        private double dimension_caja = 0;
        private int carga_max = 0;


        public camiones()
        {
            
        }
        public bool Caja_carga { get { return this.caja_carga; } set { this.caja_carga = value; } }
        public double Dimension_caja { get { return this.dimension_caja; } set { this.dimension_caja = value; } }
        public int Carga_max { get { return this.carga_max; } set { this.carga_max = value; } }

        public camiones (int id_vehiculo, string patente, long kilometros, int anios, string id_marca, string modelo, string id_segmento, string id_combustible, double precio_vta, string observaciones, string color, bool dispo, string disponibilidad, bool caja_carga,double dimension_caja,int carga_max) : base (id_vehiculo, patente, kilometros, anios, id_marca, modelo, id_segmento, id_combustible, precio_vta, observaciones, color,dispo,disponibilidad)
        {
            this.Caja_carga = caja_carga;
            this.Dimension_caja = dimension_caja;
            this.Carga_max = carga_max;
        }


        public override void MostrarDatos()
        {
            if (this.Caja_carga == true)
            {
                base.MostrarDatos(); Console.WriteLine($" - DIMENSION CAJA: {this.Dimension_caja} - CARGA MAX: {this.Dimension_caja}");
            }
            if (this.Caja_carga == false)
            {
                Console.Write("\n");
                base.MostrarDatos();  Console.WriteLine($" - CARGA MAX: {this.Carga_max}");
            }
            
        }
    }
}
