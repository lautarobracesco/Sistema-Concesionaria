using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Marca
    {
        private int id_marca;
        private string nombre_marca;

        public Marca(int id_marca, string nombre_marca)
        {
            this.Id_marca = id_marca;
            this.Nombre_marca = nombre_marca;
        }

        public int Id_marca
        {
            get { return this.id_marca; }
            set { this.id_marca = value; }
        }

        public string Nombre_marca
        {
            get { return this.nombre_marca; }
            set { this.nombre_marca = value; }
        }

        public void GenerarReporteMarca()
        {
            Console.WriteLine($"ID: {this.Id_marca} - NOMBRE: {this.Nombre_marca}");
        }
    }
}
