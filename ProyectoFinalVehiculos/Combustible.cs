using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Combustible
    {
        private int id_combustible;
        private string tipo_combustible;

        public Combustible(int id_combustible, string tipo_combustible)
        {
            this.Id_combustible = id_combustible;
            this.Tipo_combustible = tipo_combustible;
        }

        public int Id_combustible
        {
            get { return this.id_combustible; }
            set { this.id_combustible = value; }
        }

        public string Tipo_combustible
        {
            get { return this.tipo_combustible; }
            set { this.tipo_combustible = value ; }
        }

        public void GenerarReporteCombustible()
        {
            Console.WriteLine($"ID: {this.Id_combustible} - TIPO: {this.Tipo_combustible}");
        }
    }
}
