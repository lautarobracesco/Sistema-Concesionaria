using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class autocamioneta:Vehiculos
    {

        public autocamioneta() 
        {   

        }
        public autocamioneta(int id_vehiculo,string patente,long kilometros, int anios, string id_marca, string modelo, string id_segmento, string id_combustible, double precio_vta, string observaciones,string color,bool dispo,string disponibilidad) : base(id_vehiculo,patente,kilometros,anios,id_marca,modelo,id_segmento,id_combustible,precio_vta,observaciones,color,dispo,disponibilidad)
        { 

        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
        }
    }
}
