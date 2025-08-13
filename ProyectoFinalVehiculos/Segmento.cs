using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Segmento
    {
        private int id_segmento;
        private string segmento;



        public Segmento(int id_segmento, string segmento)
        {
            this.Id_segmento = id_segmento;
            this._Segmento = segmento;
        }

        public int Id_segmento 
        { 
            get { return this.id_segmento; }
            set { this.id_segmento = value; }
        }
        public string _Segmento
        {
            get { return this.segmento; }
            set { this.segmento = value; }
        }

        public void GenerarReporteSegmento()
        {
            Console.WriteLine($"ID: {this.Id_segmento} - TIPO: {this._Segmento}");
        }
    }
}
