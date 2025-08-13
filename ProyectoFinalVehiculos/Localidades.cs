using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Localidades
    {
        private int id_localidad;
        private string localidad;
        private int id_provincia;
        Provincias provincia;

        public Localidades(int id_localidad, string localidad,int id_provincia)
        {
            this.Id_localidad = id_localidad;
            this.Localidad = localidad;
            this.Id_provincia = id_provincia;
        }

        public int Id_localidad
        {
            get { return this.id_localidad; }
            set { this.id_localidad = value; }
        }

        public string Localidad
        {
            get { return this.localidad; }
            set { this.localidad = value; }
        }

        public int Id_provincia
        {
            get { return this.id_provincia; }
            set { this.id_provincia = value; }
        }

        public void GenerarReporteLocalidades()
        {
            Console.WriteLine($"ID LOCALIDAD: {this.Id_localidad} - LOCALIDAD: {this.Localidad} - ID PROVINCIA: {this.Id_provincia}");
        }
    }
}

