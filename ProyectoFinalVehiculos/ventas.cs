using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class ventas
    {
        private int id_venta;
        private int id_cliente;
        private int id_vehiculo;
        private string vehiculo;
        private string fecha_venta;
        private string fecha_entrega;
        private double subtotal;
        private double iva;
        private double descuento;
        private double total;

        public ventas(int id_venta, int id_cliente, int id_vehiculo, string vehiculo, string fecha_venta, string fecha_entrega, double subtotal, double iva, double descuento)
        {
            this.Id_venta = id_venta;
            this.Id_cliente = id_cliente;
            this.Id_vehiculo = id_vehiculo;
            this.Vehiculo = vehiculo;
            this.Fecha_venta = fecha_venta;
            this.Fecha_entrega = fecha_entrega;
            this.Subtotal = subtotal;
            this.Iva = iva;
            this.Descuento = descuento;
        }

        public int Id_venta
        {
            get { return this.id_venta; }
            set { this.id_venta = value; }
        }
        public int Id_cliente
        {
            get { return this.id_cliente; }
            set { this.id_cliente = value; }
        }
        public int Id_vehiculo
        {
            get { return this.id_vehiculo;}
            set { this.id_vehiculo = value;}
        }
        public string Vehiculo
        {
            get { return this.vehiculo; }
            set { this.vehiculo = value; }
        }
        public string Fecha_venta
        {
            get { return this.fecha_venta; }
            set { this.fecha_venta = value; }
        }
        public string Fecha_entrega
        {
            get { return this.fecha_entrega; }
            set { this.fecha_entrega = value; }
        }
        public double Subtotal
        {
            get { return this.subtotal; }
            set { this.subtotal = value; }
        }
        public double Iva
        {
            get { return this.iva; }
            set { this.iva = value; }
        }
        public double Descuento
        {
            get { return this.descuento; }
            set { this.descuento = value; }
        }
        public double Total
        {
            get { return (this.Subtotal + this.Iva) - ( this.Subtotal * this.Descuento/100); }
        }
        public void GenerarReporteVentas()
        {
            Console.WriteLine($"ID venta: {this.Id_venta} - Cliente: {this.Id_cliente} - Vehiculo: {this.Id_vehiculo} - Marca y Modelo: {this.Vehiculo} - Venta hecha el: {this.Fecha_venta} - Entregado el: {this.Fecha_entrega} - Total: {this.Total}");
        }
    }
}
