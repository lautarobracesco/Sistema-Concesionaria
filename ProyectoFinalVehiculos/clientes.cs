using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class clientes
    {
        private int id_cliente = 0;
        private string cliente = "";
        private long cuit = 0;
        private string direccion = "";
        private int id_localidad=0;
        private int telefono = 0;
        private string correo = "";

        public clientes() 
        {
            this.Id_cliente = 0;
            this.Cliente = "";
            this.Cuit = 0;
            this.Direccion = "";
            this.Id_localidad = 0;
            this.Telefono = 0;
            this.Correo = "";
        }

        public int Id_cliente { get { return this.id_cliente; } set { this.id_cliente = value; } }
        public string Cliente { get { return this.cliente; } set { this.cliente = value; } }
        public long Cuit { get { return this.cuit; } set { this.cuit = value; } }
        public string Direccion { get { return this.direccion; } set { this.direccion = value; } }
        public int Id_localidad { get { return this.id_localidad; } set { this.id_localidad = value; } }
        public int Telefono { get { return this.telefono; } set { this.telefono = value; } }
        public string Correo { get { return this.correo; } set { this.correo = value; } }


        public clientes(int id_cliente,string cliente,long cuit,string direccion,int id_localidad,int telefono,string correo)
        {
            this.Id_cliente = id_cliente;
            this.Cliente = cliente;
            this.Cuit = cuit;
            this.Direccion = direccion;
            this.Id_localidad = id_localidad;
            this.Telefono = telefono;
            this.Correo = correo;
        }

        public void MostrarDatosClientes()
        {
            Console.WriteLine($"ID: {this.Id_cliente} - CLIENTE: {this.Cliente} - CUIT: {this.Cuit} - DIRECCION: {this.Direccion} - LOCALIDAD: {this.Id_localidad} - TELEFONO: {this.Telefono} - CORREO: {this.Correo}");
        }
    }
}
