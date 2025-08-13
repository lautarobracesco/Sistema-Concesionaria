using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal  class Vehiculos
    {
        private int _id_vehiculo;
        private string _patente;
        private long _kilometros;
        private int _anio;
        private string _id_marca;
        private string _modelo;
        private string _id_segmento;
        private string _id_combustible;
        private double _precio_vta;
        private string _observaciones;
        private string _color;
        private bool dispo;
        private string disponibilidad;
        public Vehiculos()
        {
            this.Id_vehiculo = 0;
            this.Patente = "";
            this.Kilometros = 0;
            this.Anio = 0;
            this.Id_marca = "";
            this.Modelo = "";
            this.Id_segmento = "";
            this.Id_combustible = "";
            this.Precio_vta= 0;
            this.Observaciones = "";
            this.Color = "";
            this.Dispo = false;
            this.Disponibilidad = "";
        }
        public Vehiculos(int id_vehiculo, string patente, long kilometros, int anio, string id_marca, string modelo, string id_segmento, string id_combustible, double precio_vta, string observaciones, string color,bool dispo,string disponibilidad)
        {
            this.Id_vehiculo = id_vehiculo;
            this.Patente = patente;
            this.Kilometros = kilometros;
            this.Anio = anio;
            this.Id_marca = id_marca;
            this.Modelo = modelo;
            this.Id_segmento = id_segmento;
            this.Id_combustible = id_combustible;
            this.Precio_vta = precio_vta;
            this.Observaciones = observaciones;
            this.Color = color;
            this.Dispo = dispo;
            this.Disponibilidad = disponibilidad;
        }

        public int Id_vehiculo { get { return this._id_vehiculo; } set { this._id_vehiculo = value; } }
        public string Patente { get { return this._patente; } set { this._patente = value; } }
        public long Kilometros { get { return this._kilometros; }set { this._kilometros = value;} }
        public int Anio { get { return this._anio; } set { this._anio = value; } }    
        public string Id_marca { get { return this._id_marca; } set { this._id_marca = value;} }
        public string Modelo { get { return this._modelo; } set { this._modelo = value; } }
        public string Id_segmento { get { return this._id_segmento; } set { this._id_segmento = value; } }
        public string Id_combustible { get { return this._id_combustible; } set { this._id_combustible = value; } }   
        public double Precio_vta { get { return this._precio_vta; } set { this._precio_vta = value;} }
        public string Observaciones { get { return this._observaciones; } set { this._observaciones = value; } }  
        public string Color{get{ return this._color; } set { this._color = value; } }
        public bool Dispo { get { return this.dispo; } set { this.dispo = value; } }
        public string Disponibilidad { get { return this.disponibilidad; } set { this.disponibilidad = value; } }
        public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {this.Id_vehiculo} PATENTE: {this.Patente} KILOMETROS: {this.Kilometros} ANIOS: {this.Anio} MARCA: {this.Id_marca} MODELO: {this.Modelo} SEGMENTO: {Id_segmento} COMBUSTIBLE: {this.Id_combustible} PRECIO: {this.Precio_vta} OBSERVACIONES: {this.Observaciones} COLOR: {this.Color} DISPONIBLE: {this.Disponibilidad} ");
        }
        
    }
}
