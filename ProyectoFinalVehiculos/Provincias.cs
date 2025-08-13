using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Provincias
    {
        private int id_provincia;
        private string provincia;

        public Provincias(int id_provincia, string provincia)
        {
            this.Id_provincia = id_provincia;
            this.Provincia = provincia;
        }
        public int Id_provincia
        {
            get { return this.id_provincia; }
            set { this.id_provincia = value; }
        }

        public string Provincia
        {
            get { return this.provincia; }
            set { this.provincia = value; }
        }
        public void GenerarReporteProvincias()
        {
            Console.WriteLine($"ID: {this.Id_provincia} - PROVINCIA: {this.Provincia}");
        }
    }
}
