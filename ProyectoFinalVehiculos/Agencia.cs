using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalVehiculos
{
    internal class Agencia
    {
        private List<autocamioneta> listaAutosCamionetas;
        private List<Segmento> listaSegmentos;
        private List<Combustible> listaCombustibles;
        private List<Marca> listaMarca;
        private List<ventas> listaVentas;
        private List<camiones> listaCamiones;
        private List<clientes> listaClientes;
        private List<motos> listaMotos;
        private List<Localidades> listaLocalidades;
        private List<Provincias> listaProvincias;
        private List<autocamioneta> listaAutoCamionetasDisponible;
        private List<camiones> listaCamionesDisponible;
        private List<motos> listaMotosDisponible;


        public Agencia()
        {
            this.listaAutosCamionetas = new List<autocamioneta>();
            this.listaSegmentos = new List<Segmento>();
            this.listaCombustibles = new List<Combustible>();
            this.listaMarca = new List<Marca>();
            this.listaVentas = new List<ventas>();
            this.listaCamiones = new List<camiones>();
            this.listaClientes = new List<clientes>();
            this.listaMotos = new List<motos>();
            this.listaLocalidades = new List<Localidades>();
            this.listaProvincias = new List<Provincias>();
            this.listaAutoCamionetasDisponible = new List<autocamioneta>();
            this.listaCamionesDisponible = new List<camiones>();
            this.listaMotosDisponible = new List<motos>();
        }


        //METODOS(crud) DE AUTOS/CAMIONETAS AQUI DEBAJO:
        public void ListarAutosCamioneta(string nombrearchivoAutosCamionetas)    //ACA LLENAMOS LAS LISTAS
        {
            listaAutosCamionetas.Clear();
            listaAutoCamionetasDisponible.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoAutosCamionetas, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoAutosCamionetas))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    autocamioneta autos = new autocamioneta(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12]);
                    listaAutosCamionetas.Add(autos);
                    if (autos.Dispo== true)
                    {
                        listaAutoCamionetasDisponible.Add(autos);
                    }
                }
            }

            
            Archivo.Close();
            Leer.Close();
            
        }      
        public void AltaAutosCamionetas(string nombrearchivoAutosCamionetas) //hecho
        {
            autocamioneta autoaux;
            string nombrearchivoMarcas = "marcas.txt";
            string nombrearchivocombustible = "combustibles.txt";
            string nombrearchivosegmento = "segmentos.txt";
            //listaAutosCamionetas.Clear();
            ListarMarcas(nombrearchivoMarcas);
            ListarCombustibles(nombrearchivocombustible);
            ListarSegmento(nombrearchivosegmento);
            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("autoscamionetas.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int idvehiculo=0,  Anio = 0, idmarca=0,idsegmento=0,idcombustible=0;
            string patente = "", modelo = "", observaciones = "", color = "",marcaFinal="",segmentoFinal="",combustibleFinal="", idmarcacadena= "", idsegmentocadena= "", idcombustiblecadena= "", kilometroscadena= "", preciovtacadena= "", aniocadena= "",disponibilidad="";
            long kilometros = 0;
            double preciovta = 0;
            bool dispo = false;




            //COMPROBACION //HACER COMPROBACION DE ID-PATENTE

            if (listaAutosCamionetas.Count == 0)
            {
                idvehiculo = 1;
            }
            else
            {
              idvehiculo = listaAutosCamionetas[listaAutosCamionetas.Count - 1].Id_vehiculo + 1;
            }

            Console.WriteLine("ID: " + idvehiculo);

            Console.WriteLine("INGRESE ANIO: ");
            aniocadena = Console.ReadLine();
            while (int.TryParse(aniocadena, out Anio) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                aniocadena = Console.ReadLine();
            }

            bool llave = false;
            while (!llave) {
                MostrarListaMarcas();
            Console.WriteLine("INGRESE EL ID MARCA");
                idmarcacadena = Console.ReadLine();
                while (int.TryParse(idmarcacadena, out idmarca) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idmarcacadena = Console.ReadLine();
                }
                foreach (Marca marc in listaMarca)
                {
                    if (idmarca == marc.Id_marca)
                    {
                        marcaFinal = marc.Nombre_marca;
                        llave = true;
                    }  
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("INGRESE EL MODELO");
            modelo = Console.ReadLine();
            
            llave = false;
            while (!llave) {
                MostrarListaSegmentos();
                Console.WriteLine("INGRESE ID DE SEGMENTO");
                idsegmentocadena = Console.ReadLine();
                while (int.TryParse(idsegmentocadena, out idsegmento) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idsegmentocadena = Console.ReadLine();
                }
                foreach (Segmento sgmnt in listaSegmentos)
                {
                    if (idsegmento == sgmnt.Id_segmento)
                    {
                        segmentoFinal = sgmnt._Segmento;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            llave = false;
            while (!llave)
            {
                MostrarListaCombustibles();
                Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                idcombustiblecadena = Console.ReadLine();
                while (int.TryParse(idcombustiblecadena, out idcombustible) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idcombustiblecadena = Console.ReadLine();
                }
                foreach (Combustible cmbstbl in listaCombustibles)
                {
                    if (idcombustible == cmbstbl.Id_combustible)
                    {
                        combustibleFinal = cmbstbl.Tipo_combustible;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }
            

            Console.WriteLine("INGRESE LA PATENTE: ");
            patente = Console.ReadLine();

            Console.WriteLine("INGRESE OBSERVACION: ");
            observaciones = Console.ReadLine();

            Console.WriteLine("INGRESE COLOR: ");
            color = Console.ReadLine();

            Console.WriteLine("INGRESE EL KILOMETRAJE: ");
            kilometroscadena = Console.ReadLine();
            while (long.TryParse(kilometroscadena, out kilometros) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                kilometroscadena = Console.ReadLine();
            }

            Console.WriteLine("INGRESE EL PRECIO DE VENTA");
            preciovtacadena = Console.ReadLine();
            while (double.TryParse(preciovtacadena, out preciovta) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                preciovtacadena = Console.ReadLine();
            }


            bool key = false;
            while (!key)
            {
                Console.WriteLine("INGRESE LA DISPONIBILIDAD (si/no): ");
                string input = Console.ReadLine();
                disponibilidad = input.ToLower();
                if (disponibilidad == "si")
                {
                    dispo = true;
                    key = true;
                }
                if (disponibilidad == "no")
                {
                    dispo = false;
                    key = true;
                }
                if (key == false)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR EN EL INGRESO: (si/no)");
                }
            }


            autocamioneta altaVehiculo = new autocamioneta(idvehiculo, patente, kilometros, Anio, marcaFinal, modelo, segmentoFinal, combustibleFinal, preciovta, observaciones, color,dispo,disponibilidad);
            listaAutosCamionetas.Add(altaVehiculo);

           
            
            
            foreach(autocamioneta vehiculo in listaAutosCamionetas)
            {
                if (vehiculo.Id_vehiculo == idvehiculo) {
                    Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";"+vehiculo.Disponibilidad);
                }
            }



            Grabar.Close();
            Archivo.Close();
        }     //CAMBIAR LAS DIPOSNIBILIDAD
        public void BajaAutosCamionetas()
        {
            autocamioneta nAutocamioneta = null;
            int idauto = 0;
            bool bucle = false;
           
                
                Console.Clear();
                int flag = 0;
            while (!bucle)
            {
                MostrarListaDeAutosCamionetas();
                Console.WriteLine("INGRESE EL ID DEL VEHICULO: ");
                idauto = int.Parse(Console.ReadLine());
                foreach (autocamioneta auto in listaAutosCamionetas)
                {
                    if (auto.Id_vehiculo == idauto)
                    {
                        flag = 1;
                        bucle = true;
                        nAutocamioneta = auto;
                        nAutocamioneta.Dispo = false;
                        nAutocamioneta.Disponibilidad = "no";
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ID ERRONEO!!!");
                    Console.ReadKey();
                }
            }
                
             
            listaAutosCamionetas.Clear();
            FileStream ArchivoAC;
            StreamReader LeerAC;
            ArchivoAC = new FileStream("autoscamionetas.txt", FileMode.Open);
            LeerAC = new StreamReader(ArchivoAC);
            if (File.Exists("autoscamionetas.txt"))
            {
                while (LeerAC.EndOfStream == false)
                {
                    string cadena = LeerAC.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idauto == int.Parse(datos[0]))
                    {
                        listaAutosCamionetas.Add(nAutocamioneta);
                    }
                    else
                    {
                        autocamioneta autos = new autocamioneta(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12]);
                        listaAutosCamionetas.Add(autos);
                    }
                }
            }

            LeerAC.Close();
            ArchivoAC.Close();

            FileStream NuevoArchivoAC;
            StreamWriter GrabarAC;
            NuevoArchivoAC = new FileStream("autoscamionetas.txt", FileMode.Create);
            GrabarAC = new StreamWriter(NuevoArchivoAC);

            foreach (autocamioneta vehiculo in listaAutosCamionetas)
            {
                GrabarAC.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad);

            }

            GrabarAC.Close();
            NuevoArchivoAC.Close();
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            
        }       //HECHA CN EXITO
        public void ModificacionAutosCamionetas(string nombrearchivoAutosCamionetas)       
        {
            autocamioneta nAutocamioneta = null;
            int marca = 0;
            int idauto=0;
            bool bucle = false;
            while (!bucle)
            {
                bool llave = false;
                foreach (autocamioneta auto in listaAutosCamionetas)
                {
                    Console.WriteLine($"ID: {auto.Id_vehiculo} Vehiculo: {auto.Id_marca} {auto.Modelo} - DISPONIBILIDAD: {auto.Disponibilidad}");
                }



                Console.WriteLine("\nINGRESE EL ID DEL VEHICULO A MODIFICAR: ");
                string idautocadena = Console.ReadLine();
                while (int.TryParse(idautocadena, out idauto) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idautocadena = Console.ReadLine();
                }

                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (autocamioneta auto in listaAutosCamionetas)
                {
                    if (auto.Id_vehiculo == idauto)
                    {
                        nAutocamioneta = auto;
                    }
                }

                for (int i = 0; i < listaAutosCamionetas.Count; i++)
                {
                    if (listaAutosCamionetas[i].Id_vehiculo == idauto)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("2-PATENTE: " + listaAutosCamionetas[i].Patente + "\n" + "3-KILOMETROS: " + listaAutosCamionetas[i].Kilometros + "\n" + "4-OPCION AÑO: " + listaAutosCamionetas[i].Anio + "\n" + "5-MARCA: " + listaAutosCamionetas[i].Id_marca + "\n" + "6-MODELO: " + listaAutosCamionetas[i].Modelo + "\n" + "7-SEGMENTO: " + listaAutosCamionetas[i].Id_segmento + "\n" + "8-COMBUSTIBLE: " + listaAutosCamionetas[i].Id_combustible + "\n" + "9-PRECIO VENTA: " + listaAutosCamionetas[i].Precio_vta + "\n" + "10-OBSERVACIONES: " + listaAutosCamionetas[i].Observaciones + "\n" + "11-COLOR: " + listaAutosCamionetas[i].Color + "\n" + "12-DISPONIBILIDAD: " + listaAutosCamionetas[i].Disponibilidad);
                        marca = i;
                    }
                }
                if (aux == 0)
                {
                    Console.Clear();
                    Console.WriteLine("INEXSISTENTE");
                }

                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 2:
                        Console.WriteLine("Ingrese la nueva patente: ");
                        string nPatente = Console.ReadLine();
                        nAutocamioneta.Patente = nPatente;
                        break;
                    case 3:
                        Console.WriteLine("Ingrese el nuevo kilometraje: ");
                        long nKilometraje;
                        string cadena = Console.ReadLine();
                        while (long.TryParse(cadena, out nKilometraje) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadena = Console.ReadLine();
                        }
                        nAutocamioneta.Kilometros = nKilometraje;
                        break;
                    case 4:
                        Console.WriteLine("Ingrese el nuevo anio: ");
                        int nAnio;
                        string cadena2 = Console.ReadLine();
                        while (int.TryParse(cadena2, out nAnio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadena2 = Console.ReadLine();
                        }
                        nAutocamioneta.Anio = nAnio;
                        break;
                    case 5:
                        Console.Clear();
                        string marcaFinal = " ";
                        int idmarca;
                        bool llave1 = false;
                        while (!llave1)
                        {
                            MostrarListaMarcas();
                            Console.WriteLine("INGRESE EL NUEVO ID MARCA");
                            string cadena3 = Console.ReadLine();
                            while (int.TryParse(cadena3, out idmarca) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                cadena3 = Console.ReadLine();
                            }
                            foreach (Marca marc in listaMarca)
                            {
                                if (idmarca == marc.Id_marca)
                                {
                                    marcaFinal = marc.Nombre_marca;
                                    llave1 = true;
                                }
                            }
                            if (llave1 == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nAutocamioneta.Id_marca = marcaFinal;
                        break;
                    case 6:
                        Console.WriteLine("Ingrese el nuevo modelo: ");
                        string nModelo = Console.ReadLine();
                        nAutocamioneta.Modelo = nModelo;
                        break;
                    case 7:
                        int idsegmento;
                        string segmentoFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaSegmentos();
                            Console.WriteLine("INGRESE ID DE SEGMENTO");
                            string cadena4 = Console.ReadLine();
                            while (int.TryParse(cadena4, out idsegmento) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                cadena4 = Console.ReadLine();
                            }
                            foreach (Segmento sgmnt in listaSegmentos)
                            {
                                if (idsegmento == sgmnt.Id_segmento)
                                {
                                    segmentoFinal = sgmnt._Segmento;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nAutocamioneta.Id_segmento = segmentoFinal;
                        break;
                    case 8:
                        int idcombustible;
                        string combustibleFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaCombustibles();
                            Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                            string cadena5 = Console.ReadLine();
                            while (int.TryParse(cadena5, out idcombustible) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                cadena5 = Console.ReadLine();
                            }
                            foreach (Combustible cmbstbl in listaCombustibles)
                            {
                                if (idcombustible == cmbstbl.Id_combustible)
                                {
                                    combustibleFinal = cmbstbl.Tipo_combustible;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nAutocamioneta.Id_combustible = combustibleFinal;
                        break;
                    case 9:
                        Console.WriteLine("Ingrese el nuevo precio: ");
                        int nPrecio;
                        string cadena6 = Console.ReadLine();
                        while (int.TryParse(cadena6, out nPrecio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadena6 = Console.ReadLine();
                        }
                        nAutocamioneta.Precio_vta = nPrecio;
                        break;
                    case 10:
                        Console.WriteLine("Ingrese las nuevas observaciones: ");
                        string nObservaciones = Console.ReadLine();
                        nAutocamioneta.Observaciones = nObservaciones;
                        break;
                    case 11:
                        Console.WriteLine("Ingrese el nuevo color: ");
                        string nColor = Console.ReadLine();
                        nAutocamioneta.Color = nColor;
                        break;
                    case 12:
                        bool key = false;
                        int flag = 0;
                        while (!key)
                        {
                            if (nAutocamioneta.Disponibilidad == "si")
                            {
                                flag = 1;
                                key = true;
                            }
                            if (nAutocamioneta.Disponibilidad == "no")
                            {
                                nAutocamioneta.Disponibilidad = "si";
                                nAutocamioneta.Dispo = true;
                                key = true;
                            }
                        }
                        if (flag == 1)
                        {
                            nAutocamioneta.Disponibilidad = "no";
                            nAutocamioneta.Dispo = false;
                            key = true;
                        }
                        break;
                }
            
            }

            listaAutosCamionetas.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoAutosCamionetas, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoAutosCamionetas))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idauto == int.Parse(datos[0]))
                    {
                        listaAutosCamionetas.Add(nAutocamioneta);
                    }
                    else { 
                    autocamioneta autos = new autocamioneta(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12]);
                    listaAutosCamionetas.Add(autos);
                    }
                }
            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("autoscamionetas.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (autocamioneta vehiculo in listaAutosCamionetas)
            {
               Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color+";"+vehiculo.Dispo+";"+vehiculo.Disponibilidad);
   
            }

            Grabar.Close();
            NuevoArchivo.Close();

        }               //FUNCA PIOLA ???? SI FUNCA PIOLA LA OCNCHA DE TU LA PUTA LORA
        public void MostrarListaDeAutosCamionetas()
        {
            foreach (autocamioneta vehiculo in listaAutosCamionetas)
            {
                vehiculo.MostrarDatos();
            }
        }                       


      
        //METODOS(CRUD) LOCALIDADES:
        public void ListarLocalidades(string nombrearchivoLocalidades)
        {
          listaLocalidades.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoLocalidades, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(';');
                Localidades localidad = new Localidades(int.Parse(datos[0]), datos[1], int.Parse(datos[2]));
                listaLocalidades.Add(localidad);
            }
            leer.Close();
            Archivo.Close();
        }
        public void MostrarListaLocalidades()
        {
            foreach(Localidades localidad in listaLocalidades)
            {
                localidad.GenerarReporteLocalidades();
            }
        }
        public void AltaLocalidad(string nombrearchivoLocalidades)
        {
            ListarLocalidades(nombrearchivoLocalidades);

            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("localidades.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int id_localidad = 0,id_provincia=0,encontrado=0;
            string nLocalidad = "";

            //COMPROBACION 

            if (listaLocalidades.Count == 0)
            {
                id_localidad = 1;
            }
            else
            {
                id_localidad = listaLocalidades[listaLocalidades.Count - 1].Id_localidad + 1;
            }

            Console.WriteLine("INGRESE LA NUEVA LOCALIDAD: ");
            nLocalidad = Console.ReadLine();

            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                foreach (Provincias provincia in listaProvincias)
                {
                    provincia.GenerarReporteProvincias();
                }
                Console.WriteLine("\nINGRESE LA PROVINCIA POR SU ID: ");
                id_provincia = int.Parse(Console.ReadLine());

                foreach(Provincias provincia in listaProvincias)
                {
                    if (id_provincia == provincia.Id_provincia)
                    {
                        bucle = true;
                        encontrado = 1;
                    } 
                }

                if (encontrado == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ID ERRONEO! ");
                }
            }

            
            Localidades altaLocalidad= new Localidades(id_localidad, nLocalidad, id_provincia);
            listaLocalidades.Add(altaLocalidad);

            foreach (Localidades localidad in listaLocalidades)
            {
                if (localidad.Id_localidad == id_localidad) { 
                    Grabar.WriteLine(localidad.Id_localidad + ";" + localidad.Localidad + ";" + localidad.Id_provincia);
                }
            }

            Grabar.Close();
            Archivo.Close();

        }
        public void ModificarLocalidad(string nombrearchivoLocalidades)
        {
            
            Localidades nLocalidad = null;
            int local;
            int id_localidad = 0;
            bool bucle = false;
            while (!bucle)
            {
                ListarLocalidades(nombrearchivoLocalidades);
                MostrarListaLocalidades();
                Console.WriteLine("INGRESE EL ID DE LA LOCALIDAD A MODIFICAR: ");
                string id_localidadcadena = Console.ReadLine();
                while (int.TryParse(id_localidadcadena, out id_localidad) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    id_localidadcadena = Console.ReadLine();
                }


                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (Localidades localidad in listaLocalidades)
                {
                    if (localidad.Id_localidad == id_localidad)
                    {
                        nLocalidad = localidad;
                    }
                }

                for (int i = 0; i < listaLocalidades.Count; i++)
                {
                    if (listaLocalidades[i].Id_localidad == id_localidad)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("1-LOCALIDAD: " + listaLocalidades[i].Localidad + "\n" + "2-COD_PROVINCIA: " + listaLocalidades[i].Id_provincia); //PREGUNTAR AL PROFE SOBRE SI MODIFICAR EL SUBTOTAL, IVA Y DESCUENTO.
                        local = i;
                    }
                }


                if (aux == 0)
                {
                    Console.WriteLine("INEXISTENTE!");
                }

                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese la nueva localidad: ");
                        string nueLocalidad = Console.ReadLine();
                        nLocalidad.Localidad = nueLocalidad;
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el nuevo ID de Provincia: ");
                        int id_prov = int.Parse(Console.ReadLine());
                        nLocalidad.Id_provincia = id_prov;
                        break;
                }
            }


            listaLocalidades.Clear();
            FileStream Archivo;
            StreamReader leer;
            Archivo = new FileStream(nombrearchivoLocalidades, FileMode.Open);
            leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoLocalidades))
            {
                while (leer.EndOfStream == false)
                {
                    string cadena = leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id_localidad == int.Parse(datos[0]))
                    {
                        listaLocalidades.Add(nLocalidad);
                    }
                    else
                    {
                        Localidades localidad = new Localidades(int.Parse(datos[0]), datos[1], int.Parse(datos[2]));
                        listaLocalidades.Add(localidad);
                    }
                }
            }
            leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream(nombrearchivoLocalidades, FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (Localidades locali in listaLocalidades)
            {
                Grabar.WriteLine(locali.Id_localidad+";"+locali.Localidad + ";" + locali.Id_provincia);
            }
            Grabar.Close();
            NuevoArchivo.Close();
        }
        public void BajaLocalidades(string nombrearchivoLocalidades)
        {
            FileStream Archivo;
            StreamWriter grabar;
            Archivo = new FileStream(nombrearchivoLocalidades, FileMode.Create);
            grabar = new StreamWriter(Archivo);

            int id = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarListaLocalidades();

                Console.WriteLine("\n INGRESE EL ID DE LA LOCALIDAD: ");
                id = int.Parse(Console.ReadLine()); 
                for (int i = 0; i<listaLocalidades.Count; i++)
                {
                    if (listaLocalidades[i].Id_localidad == id)
                    {
                        bucle = true;
                        flag = 1;
                        listaLocalidades.Remove(listaLocalidades[i]);
                    }
                }
                if(flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }
            foreach(Localidades localidad in listaLocalidades)
            {
                grabar.WriteLine(localidad.Id_localidad + ";" + localidad.Localidad + ";" + localidad.Id_provincia);
            }
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            grabar.Close();
            Archivo.Close();
        }


 
        //METODOS(CRUD) PROVINCIAS : 
        public void ListarProvincias(string nombrearchivoProvincias)
        {
            listaProvincias.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoProvincias, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(';');
                Provincias provincia = new Provincias(int.Parse(datos[0]), datos[1]);
                listaProvincias.Add(provincia);
            }
            leer.Close();
            Archivo.Close();
        }
        public void MostrarListaProvincias()
        {
            foreach(Provincias provincia in listaProvincias)
            {
                provincia.GenerarReporteProvincias();
            }
        }   
        public void AltaProvincia(string nombrearchivoProvincias)
        {
            ListarProvincias(nombrearchivoProvincias);

            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("provincias.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int id = 0;
            string nProvincia= "";

            //COMPROBACION 

            if (listaProvincias.Count == 0)
            {
                id= 1;
            }
            else
            {
                id = listaProvincias[listaProvincias.Count - 1].Id_provincia + 1;
            }

            Console.WriteLine("INGRESE LA PROVINCIA: ");
            nProvincia = Console.ReadLine();

            Provincias altaProvincia = new Provincias(id, nProvincia);
            listaProvincias.Add(altaProvincia);

            foreach (Provincias provincia in listaProvincias)
            {
                if (id== provincia.Id_provincia)
                {
                    Grabar.WriteLine(provincia.Id_provincia+ ";" + provincia.Provincia);
                }
            }
            Grabar.Close();
            Archivo.Close();

        }
        public void BajaProvincia()
        {
            FileStream Archivo;
            StreamWriter grabar;
            Archivo = new FileStream("provincias.txt", FileMode.Create);
            grabar = new StreamWriter(Archivo);

            int id = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarListaProvincias();

                Console.WriteLine("\n INGRESE EL ID DE LA PROVINCIA: ");
                id = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaProvincias.Count; i++)
                {
                    if (listaProvincias[i].Id_provincia == id)
                    {
                        bucle = true;
                        flag = 1;
                        listaProvincias.Remove(listaProvincias[i]);
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }
            foreach (Provincias provincia in listaProvincias)
            {
                grabar.WriteLine(provincia.Id_provincia + ";" + provincia.Provincia);
            }
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            grabar.Close();
            Archivo.Close();
        }   
        public void ModificacionProvincia(string nombrearchivoProvincias)
        {
            Provincias modificacionProvincia=null;
            string nProvincia = "";
            ListarProvincias(nombrearchivoProvincias);
            MostrarListaProvincias();
            Console.WriteLine("-------------------");
            Console.WriteLine("INGRESE EL ID DE LA PROVINCIA QUE DESEA MODIFICAR: ");
            int id=0;
            string idcadena = Console.ReadLine();
            while (int.TryParse(idcadena, out id) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                idcadena = Console.ReadLine();
            }

            foreach (Provincias provincia in listaProvincias)
            {
                if (id == provincia.Id_provincia)
                {
                    modificacionProvincia=provincia;
                }
            }

            Console.WriteLine("INGRESE LA NUEVA PROVINCIA");
             nProvincia = Console.ReadLine();
            modificacionProvincia.Provincia = nProvincia;
           




            listaProvincias.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoProvincias, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoProvincias))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id == int.Parse(datos[0]))
                    {
                        listaProvincias.Add(modificacionProvincia);
                    }
                    else
                    {
                        Provincias provincia = new Provincias(int.Parse(datos[0]), datos[1]);
                        listaProvincias.Add(provincia);
                    }
                }
            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("provincias.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (Provincias provincia in listaProvincias)
            {
                Grabar.WriteLine(provincia.Id_provincia + ";" + provincia.Provincia);
            }

            Grabar.Close();
            NuevoArchivo.Close();
        }       

        //METODOS(CRUD) DE SEGMENTOS
        public void ListarSegmento(string nombrearchivoSegmentos)  
        {
            listaSegmentos.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoSegmentos, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(';');
                Segmento Segm = new Segmento(int.Parse(datos[0]), datos[1]);
                listaSegmentos.Add(Segm);
            }
            leer.Close();
            Archivo.Close();
        }  //LLENAMOS LSITA DE SEGMENTOS
        public void MostrarListaSegmentos()
        {
           foreach(Segmento segm in listaSegmentos)
            {
                segm.GenerarReporteSegmento();
            }
        } //MOSTRAR LISTA DE SEGMENTOS 
        public void AltaSegmentos(string nombrearchivoSegmentos)
        {
            //Segmento altaSegmento;
            ListarSegmento(nombrearchivoSegmentos);


            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("segmentos.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int id_segmento = 0;
            string nSegmento = "";

            //COMPROBACION 

            if (listaSegmentos.Count == 0)
            {
                id_segmento = 1;
            }
            else
            {
                id_segmento = listaSegmentos[listaSegmentos.Count - 1].Id_segmento + 1;
            }

            Console.WriteLine("INGRESE EL NUEVO SEGMENTO: ");
            nSegmento = Console.ReadLine();

            Segmento altaSegmento = new Segmento(id_segmento,nSegmento);
            listaSegmentos.Add(altaSegmento);

            foreach(Segmento segmento in listaSegmentos)
            {
                if (id_segmento == segmento.Id_segmento)
                {
                    Grabar.WriteLine(segmento.Id_segmento + ";" + segmento._Segmento);
                }
            }
            Grabar.Close();
            Archivo.Close();

        }
        public void BajaSegmento()
        {
            FileStream Archivo;
            StreamWriter grabar;
            Archivo = new FileStream("segmentos.txt", FileMode.Create);
            grabar = new StreamWriter(Archivo);

            int id = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarListaSegmentos();

                Console.WriteLine("\n INGRESE EL ID DEL SEGMENTO: ");
                id = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaSegmentos.Count; i++)
                {
                    if (listaSegmentos[i].Id_segmento == id)
                    {
                        bucle = true;
                        flag = 1;
                        listaSegmentos.Remove(listaSegmentos[i]);
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }
            foreach (Segmento segmento in listaSegmentos)
            {
                grabar.WriteLine(segmento.Id_segmento+";"+segmento._Segmento);
            }
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            grabar.Close();
            Archivo.Close();
        }   
        public void ModificacionSegmento(string nombrearchivoSegmentos)
        {
            Segmento modificacionSegmento = null;
            string nSegmento = "";

            ListarSegmento(nombrearchivoSegmentos);
            MostrarListaSegmentos();

            Console.WriteLine("-------------------");
            Console.WriteLine("INGRESE EL ID DEL SEGMENTO QUE DESEA MODIFICAR: ");


            int id = 0;
            string idcadena = Console.ReadLine();


            while (int.TryParse(idcadena, out id) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                idcadena = Console.ReadLine();
            }

            foreach (Segmento segmento in listaSegmentos)
            {
                if (id == segmento.Id_segmento)
                {
                    modificacionSegmento = segmento;
                }
            }

            Console.WriteLine("INGRESE EL NUEVO SEGMENTO");
            nSegmento = Console.ReadLine();
            modificacionSegmento._Segmento= nSegmento;





            listaSegmentos.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoSegmentos, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoSegmentos))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id == int.Parse(datos[0]))
                    {
                        listaSegmentos.Add(modificacionSegmento);
                    }
                    else
                    {
                        Segmento segmento= new Segmento(int.Parse(datos[0]), datos[1]);
                        listaSegmentos.Add(segmento);
                    }
                }
            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("segmentos.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (Segmento segmentos in listaSegmentos)
            {
                Grabar.WriteLine(segmentos.Id_segmento + ";" + segmentos._Segmento);
            }

            Grabar.Close();
            NuevoArchivo.Close();
        }


        //METODOS(CRUD) COMBUSTIBLE
        public void ListarCombustibles(string nombrearchivocombustible)
        {
            listaCombustibles.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivocombustible, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(new char[] { ';' });
                Combustible combus = new Combustible(int.Parse(datos[0]), datos[1]);
                listaCombustibles.Add(combus);
            }
            leer.Close();
            Archivo.Close();
        }//LLENAMOS LA LISTA DE COMBUSTIBLES
        public void MostrarListaCombustibles()
        {
            foreach(Combustible combus in listaCombustibles)
            {
                combus.GenerarReporteCombustible();
            }
        }//MOSTRAR LISTA DE COMBUSTIBLES
        public void AltaCombustible(string nombrearchivoCombustible)
        {
            ListarCombustibles(nombrearchivoCombustible);


            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("combustibles.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int id = 0;
            string nCombustible = "";

            //COMPROBACION 

            if (listaCombustibles.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = listaCombustibles[listaCombustibles.Count - 1].Id_combustible + 1;
            }

            Console.WriteLine("INGRESE EL NUEVO COMBUSTIBLE: ");
            nCombustible = Console.ReadLine();

            Combustible altaCombustible = new Combustible(id, nCombustible);
            listaCombustibles.Add(altaCombustible);

            foreach (Combustible combustible in listaCombustibles)
            {
                if (id == combustible.Id_combustible)
                {
                    Grabar.WriteLine(combustible.Id_combustible+";"+combustible.Tipo_combustible);
                }
            }
            Grabar.Close();
            Archivo.Close();
        }
        public void BajaCombustible()
        {


            FileStream Archivo;
            StreamWriter grabar;
            Archivo = new FileStream("combustibles.txt", FileMode.Create);
            grabar = new StreamWriter(Archivo);

            int id = 0;
            bool bucle = false;
            while (!bucle)
            {
                int flag = 0;
                MostrarListaCombustibles();
                Console.WriteLine("------------------------------");
                Console.WriteLine("INGRESE EL ID DEL COMBUSTIBLE: ");
                id = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaCombustibles.Count; i++)
                {
                    if (listaCombustibles[i].Id_combustible == id)
                    {
                        bucle = true;
                        flag = 1;
                        listaCombustibles.Remove(listaCombustibles[i]);
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }

            foreach (Combustible combustible in listaCombustibles)
            {
                grabar.WriteLine(combustible.Id_combustible+ ";" + combustible.Tipo_combustible);
            }

            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            grabar.Close();
            Archivo.Close();
        }
        public void ModificacionCombustible(string nombrearchivoCombustible) {


            Combustible modificacionCombustible= null;
            string nCombustible = "";

            ListarCombustibles(nombrearchivoCombustible);
            MostrarListaCombustibles();

            Console.WriteLine("-------------------");
            Console.WriteLine("INGRESE EL ID DEL COMBUSTIBLE QUE DESEA MODIFICAR: ");


            int id = 0;
            string idcadena = Console.ReadLine();


            while (int.TryParse(idcadena, out id) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                idcadena = Console.ReadLine();
            }

            foreach (Combustible combus in listaCombustibles)
            {
                if (id == combus.Id_combustible)
                {
                    modificacionCombustible=combus;
                }
            }

            Console.WriteLine("INGRESE EL NUEVO COMBUSTIBLE");
            nCombustible = Console.ReadLine();
            modificacionCombustible.Tipo_combustible= nCombustible;





            listaCombustibles.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoCombustible, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoCombustible))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id == int.Parse(datos[0]))
                    {
                        listaCombustibles.Add(modificacionCombustible);
                    }
                    else
                    {
                        Combustible combus = new Combustible(int.Parse(datos[0]), datos[1]);
                        listaCombustibles.Add(combus);
                    }
                }
            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("combustibles.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (Combustible combus in listaCombustibles)
            {
                Grabar.WriteLine(combus.Id_combustible+ ";" + combus.Tipo_combustible);
            }

            Grabar.Close();
            NuevoArchivo.Close();
        }


        //METODOS(CRUD) MARCA 
        public void ListarMarcas(string nombrearchivoMarcas)
        {
            listaMarca.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoMarcas, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(new char[] { ';' });
                Marca mar = new Marca(int.Parse(datos[0]), datos[1]);
                listaMarca.Add(mar);
            }
            leer.Close();
            Archivo.Close();
        } //LLENAMOS LA LISTA DE MARCAS
        public void MostrarListaMarcas()
        {
            foreach(Marca mar in listaMarca)
            {
                mar.GenerarReporteMarca();
            }
        }       
        public void AltaMarcas(string nombrearchivoMarcas)
        {
            ListarMarcas(nombrearchivoMarcas);


            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("marcas.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int id = 0;
            string nMarca = "";

            //COMPROBACION 

            if (listaMarca.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = listaMarca[listaMarca.Count - 1].Id_marca + 1;
            }

            Console.WriteLine("INGRESE LA NUEVA MARCA: ");
            nMarca = Console.ReadLine();
            


            Marca altaMarca= new Marca(id, nMarca);
            listaMarca.Add(altaMarca);

            foreach (Marca marca in listaMarca)
            {
                if (id == marca.Id_marca)
                {
                    Grabar.WriteLine(marca.Id_marca + ";" + marca.Nombre_marca);
                }
            }
            Grabar.Close();
            Archivo.Close();
        }
        public void BajaMarcas()
        {
            FileStream Archivo;
            StreamWriter grabar;
            Archivo = new FileStream("marcas.txt", FileMode.Create);
            grabar = new StreamWriter(Archivo);

            int id = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                Console.WriteLine("INGRESE EL ID DE LA MARCA: ");
                id = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaMarca.Count; i++)
                {
                    if (listaMarca[i].Id_marca == id)
                    {
                        bucle = true;
                        flag = 1;
                        listaMarca.Remove(listaMarca[i]);
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }

            foreach (Marca marca in listaMarca)
            {
                grabar.WriteLine(marca.Id_marca + ";" + marca.Nombre_marca);
            }

            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            grabar.Close();
            Archivo.Close();
        }
        public void ModificacionMarcas(string nombrearchivoMarcas)
        {

            Marca modificacionMarca= null;
            string nMarca = "";

            ListarMarcas(nombrearchivoMarcas);
            MostrarListaMarcas();

            Console.WriteLine("-------------------");
            Console.WriteLine("INGRESE EL ID DE LA MARCA QUE DESEA MODIFICAR: ");


            int id = 0;
            string idcadena = Console.ReadLine();


            while (int.TryParse(idcadena, out id) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                idcadena = Console.ReadLine();
            }

            foreach (Marca marca in listaMarca)
            {
                if (id == marca.Id_marca)
                {
                    modificacionMarca = marca;
                }
            }

            Console.WriteLine("INGRESE LA NUEVA MARCA: ");
            nMarca = Console.ReadLine();
            modificacionMarca.Nombre_marca= nMarca;





            listaMarca.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoMarcas, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoMarcas))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id == int.Parse(datos[0]))
                    {
                        listaMarca.Add(modificacionMarca);
                    }
                    else
                    {
                        Marca marca= new Marca(int.Parse(datos[0]), datos[1]);
                        listaMarca.Add(marca);
                    }
                }
            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("marcas.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (Marca marca in listaMarca)
            {
                Grabar.WriteLine(marca.Id_marca+ ";" + marca.Nombre_marca);
            }

            Grabar.Close();
            NuevoArchivo.Close();

        }



        //METODOS(CRUD) VENTAS //falta baja y busqueda
        public void AltaVentas(string nombrearchivoventas,string nombrearchivoclientes)
        {
            autocamioneta nAutocamioneta = null;
            motos nMoto = null;
            camiones nCamion = null;
            ListarClientes(nombrearchivoclientes);
            if (listaClientes.Count > 0)
            {
                Console.Clear();
                FileStream Archivo;
                StreamWriter Grabar;
                Archivo = new FileStream("ventas.txt", FileMode.Append);
                Grabar = new StreamWriter(Archivo);
                int id_venta = 0, id_cliente = 0, id_vehiculo = 0;
                double subtotal = 0, iva, descuento, total;
                string fecha_venta, fecha_entrega;
                string id_vehiculocadena, cadenaVehiculo="";

                if (listaVentas.Count == 0)
                {
                    id_venta = 1;
                }
                else
                {
                    id_venta = listaVentas[listaVentas.Count - 1].Id_venta + 1;
                }

                
                foreach(clientes cliente in listaClientes)
                {
                    cliente.MostrarDatosClientes();
                }

                Console.Write("\nIngrese el ID del Cliente: ");
                string id_clientecadena = Console.ReadLine();
                while (int.TryParse(id_clientecadena, out id_cliente) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    id_clientecadena = Console.ReadLine();
                }

                int eleccion = 0;
                bool bucle = false;
                while (!bucle)
                {
                    Console.Clear();
                    Console.WriteLine("QUE DESEA VENDER: \n1-AUTOSCAMIONETAS.\n2-MOTOS.\n3-CAMIONES.");
                    string eleccioncadena = Console.ReadLine();
                    while (int.TryParse(eleccioncadena, out eleccion) == false)
                    {
                        Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                        eleccioncadena = Console.ReadLine();
                    }
                    switch (eleccion)
                    {
                        case 1:
                            foreach (autocamioneta vehiculo in listaAutoCamionetasDisponible)
                            {
                                vehiculo.MostrarDatos();
                            }
                            Console.Write("Ingrese el ID del Vehiculo: ");
                            id_vehiculocadena = Console.ReadLine();
                            while (int.TryParse(id_vehiculocadena, out id_vehiculo) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                id_vehiculocadena = Console.ReadLine();
                            }
                            foreach (autocamioneta vehicle in listaAutoCamionetasDisponible)
                            {
                                if (id_vehiculo == vehicle.Id_vehiculo)
                                {
                                    vehicle.Dispo = false;
                                    vehicle.Disponibilidad = "no";
                                    subtotal = vehicle.Precio_vta;
                                    bucle = true;
                                    nAutocamioneta = vehicle;
                                    cadenaVehiculo = vehicle.Id_marca + " " + vehicle.Modelo;
                                }
                            } 
                            break;
                        case 2:
                            foreach (motos vehiculo in listaMotosDisponible)
                            {
                                vehiculo.MostrarDatos();
                            }
                            Console.Write("Ingrese el ID del Vehiculo: ");
                            id_vehiculocadena = Console.ReadLine();
                            while (int.TryParse(id_vehiculocadena, out id_vehiculo) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                id_vehiculocadena = Console.ReadLine();
                            }
                            foreach (motos vehicle in listaMotosDisponible)
                            {
                                if (id_vehiculo == vehicle.Id_vehiculo)
                                {
                                    vehicle.Dispo = false;
                                    vehicle.Disponibilidad = "no";
                                    subtotal = vehicle.Precio_vta;
                                    bucle = true;
                                    nMoto = vehicle;
                                    cadenaVehiculo = vehicle.Id_marca + " " + vehicle.Modelo;
                                }
                            }  
                            break;
                        case 3:
                            foreach (camiones vehiculo in listaCamionesDisponible)
                            {
                                vehiculo.MostrarDatos();
                            }
                            Console.Write("Ingrese el ID del Vehiculo: ");
                            id_vehiculocadena = Console.ReadLine();
                            while (int.TryParse(id_vehiculocadena, out id_vehiculo) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                id_vehiculocadena = Console.ReadLine();
                            }
                            foreach (camiones vehicle in listaCamionesDisponible)
                            {
                                if (id_vehiculo == vehicle.Id_vehiculo)
                                {
                                    vehicle.Dispo = false;
                                    vehicle.Disponibilidad = "no";
                                    subtotal = vehicle.Precio_vta;
                                    bucle = true;
                                    nCamion = vehicle;
                                    cadenaVehiculo = vehicle.Id_marca + " " + vehicle.Modelo;
                                }
                            }
                            break;
                        default:
                            Console.WriteLine("INGRESO ERRONEO!!!");
                            Console.ReadKey();
                            break;
                    }
                }

                Console.WriteLine("Ingrese la Fecha de Venta: DD/MM/YYYY");
                fecha_venta = Console.ReadLine();

                Console.WriteLine("Ingrese la Fecha de Entrega: DD/MM/YYYY");
                fecha_entrega = Console.ReadLine();

                Console.Write("Ingrese el Iva: ");
                string ivacadena = Console.ReadLine();
                while (double.TryParse(ivacadena, out iva) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    ivacadena = Console.ReadLine();
                }

                Console.Write("Ingrese el descuento: ");
                string descuentocadena = Console.ReadLine();
                while (double.TryParse(descuentocadena, out descuento) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    descuentocadena = Console.ReadLine();
                }

                ventas altaVentas = new ventas(id_venta, id_cliente, id_vehiculo, cadenaVehiculo, fecha_venta, fecha_entrega, subtotal, iva, descuento);
                listaVentas.Add(altaVentas);
                foreach (ventas vent in listaVentas)
                {
                    if (id_venta == vent.Id_venta)
                    {
                        Grabar.WriteLine(vent.Id_venta + ";" + vent.Id_cliente + ";" + vent.Id_vehiculo + ";" + vent.Vehiculo + ";" + vent.Fecha_venta + ";" + vent.Fecha_entrega + ";" + vent.Subtotal + ";" + vent.Iva + ";" + vent.Descuento);
                    }
                }
                switch (eleccion)
                {
                    case 1:
                        listaAutosCamionetas.Clear();
                        FileStream ArchivoAC;
                        StreamReader LeerAC;
                        ArchivoAC = new FileStream("autoscamionetas.txt", FileMode.Open);
                        LeerAC = new StreamReader(ArchivoAC);
                        if (File.Exists("autoscamionetas.txt"))
                        {
                            while (LeerAC.EndOfStream == false)
                            {
                                string cadena = LeerAC.ReadLine();
                                string[] datos = cadena.Split(';');
                                if (id_vehiculo == int.Parse(datos[0]))
                                {
                                    listaAutosCamionetas.Add(nAutocamioneta);
                                }
                                else
                                {
                                    autocamioneta autos = new autocamioneta(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12]);
                                    listaAutosCamionetas.Add(autos);
                                }
                            }
                        }

                        LeerAC.Close();
                        ArchivoAC.Close();

                        FileStream NuevoArchivoAC;
                        StreamWriter GrabarAC;
                        NuevoArchivoAC = new FileStream("autoscamionetas.txt", FileMode.Create);
                        GrabarAC = new StreamWriter(NuevoArchivoAC);

                        foreach (autocamioneta vehiculo in listaAutosCamionetas)
                        {
                            GrabarAC.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad);

                        }

                        GrabarAC.Close();
                        NuevoArchivoAC.Close();
                        break;
                    case 2:
                        listaMotos.Clear();
                        FileStream ArchivoMO;
                        StreamReader LeerMO;
                        ArchivoMO = new FileStream("motos.txt", FileMode.Open);
                        LeerMO = new StreamReader(ArchivoMO);
                        if (File.Exists("motos.txt"))
                        {
                            while (LeerMO.EndOfStream == false)
                            {
                                string cadena = LeerMO.ReadLine();
                                string[] datos = cadena.Split(';');
                                if (id_vehiculo == int.Parse(datos[0]))
                                {
                                    listaMotos.Add(nMoto);
                                }
                                else
                                {
                                    motos moto = new motos(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], int.Parse(datos[13]));
                                    listaMotos.Add(moto);
                                }
                            }
                        }

                        LeerMO.Close();
                        ArchivoMO.Close();

                        FileStream NuevoArchivoMO;
                        StreamWriter GrabarMO;
                        NuevoArchivoMO = new FileStream("motos.txt", FileMode.Create);
                        GrabarMO = new StreamWriter(NuevoArchivoMO);

                        foreach (motos vehiculo in listaMotos)
                        {
                            GrabarMO.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad + ";" + vehiculo.Cilindrada);

                        }

                        GrabarMO.Close();
                        NuevoArchivoMO.Close();
                        break;
                    case 3:
                        listaCamiones.Clear();
                        FileStream ArchivoCAM;
                        StreamReader LeerCAM;
                        ArchivoCAM = new FileStream("camiones.txt", FileMode.Open);
                        LeerCAM = new StreamReader(ArchivoCAM);
                        if (File.Exists("camiones.txt"))
                        {
                            while (LeerCAM.EndOfStream == false)
                            {
                                string cadena = LeerCAM.ReadLine();
                                string[] datos = cadena.Split(';');
                                if (id_vehiculo == int.Parse(datos[0]))
                                {
                                    listaCamiones.Add(nCamion);
                                }
                                else
                                {
                                    camiones autos = new camiones(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], bool.Parse(datos[13]), double.Parse(datos[14]), int.Parse(datos[15]));
                                    listaCamiones.Add(autos);
                                }
                            }
                        }

                        LeerCAM.Close();
                        ArchivoCAM.Close();

                        FileStream NuevoArchivoCAM;
                        StreamWriter GrabarCAM;
                        NuevoArchivoCAM = new FileStream("camiones.txt", FileMode.Create);
                        GrabarCAM = new StreamWriter(NuevoArchivoCAM);

                        foreach (camiones vehiculo in listaCamiones)
                        {
                            GrabarCAM.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad + ";" + vehiculo.Caja_carga + ";" + vehiculo.Dimension_caja + ";" + vehiculo.Carga_max);
                        }

                        GrabarCAM.Close();
                        NuevoArchivoCAM.Close();
                        break;
                }

                Grabar.Close();
                Archivo.Close();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("ERROR! - NO HAY CLIENTES ACTIVOS");
            }

        }//Creamos ventas
        public void MostrarDatosVentas()
        {
            foreach(ventas ven in listaVentas)
            {
                ven.GenerarReporteVentas();
            }
        }//MOSTRAMOS EL REPORTE DE VENTAS
        public void ListarVentas(string nombrearchivoventas)
        {
            listaVentas.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoventas, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(new char[] { ';' });
                ventas ven = new ventas(int.Parse(datos[0]), int.Parse(datos[1]), int.Parse(datos[2]), datos[3], datos[4], datos[5], int.Parse(datos[6]), int.Parse(datos[7]), int.Parse(datos[8]));
                listaVentas.Add(ven);
            }
            leer.Close();
            Archivo.Close();

        }        //LLENAMOS LAS LISTA DE VENTAS
        public void ModificarVentas(string nombrearchivoventas)
        {
            ventas nVentas = null;
            int vtas;
            int id_ventas = 0;
            bool bucle = false;
            while (!bucle)
            {
                MostrarDatosVentas();
                Console.WriteLine("INGRESE EL ID DE LA VENTA A MODIFICAR: ");
                string id_ventascadena = Console.ReadLine();
                while (int.TryParse(id_ventascadena, out id_ventas) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    id_ventascadena = Console.ReadLine();
                }
                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (ventas ven in listaVentas)
                {
                    if (ven.Id_venta == id_ventas)
                    {
                        nVentas = ven;
                    }
                }
                for (int i = 0; i < listaVentas.Count; i++)
                {
                    if (listaVentas[i].Id_venta == id_ventas)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("1-CLIENTE: " + listaVentas[i].Id_cliente + "\n" + "2-VEHICULO: " + listaVentas[i].Id_vehiculo + "\n" + "3-FECHA DE VENTA: " + listaVentas[i].Fecha_venta + "\n" + "4-FECHA DE ENTREGA: " + listaVentas[i].Fecha_entrega); //PREGUNTAR AL PROFE SOBRE SI MODIFICAR EL SUBTOTAL, IVA Y DESCUENTO.
                        vtas = i;
                    }
                }
                if (aux == 0)
                {
                    Console.WriteLine("INEXISTENTE!");
                }
                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el ID del nuevo cliente: ");
                        int nID_Cliente;
                        string id_clientecadena = Console.ReadLine();
                        while (int.TryParse(id_clientecadena, out nID_Cliente) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            id_clientecadena = Console.ReadLine();
                        }
                        nVentas.Id_cliente = nID_Cliente;
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el ID del nuevo vehiculo: ");
                        int nID_Vehiculo;
                        string id_vehiculocadena = Console.ReadLine();
                        while (int.TryParse(id_vehiculocadena, out nID_Vehiculo) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            id_vehiculocadena = Console.ReadLine();
                        }
                        nVentas.Id_vehiculo = nID_Vehiculo;
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la nueva fecha de venta DD/MM/YYYY");
                        string nFechaVenta = Console.ReadLine();
                        nVentas.Fecha_venta = nFechaVenta;
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la nueva fecha de entrega DD/MM/YYYY");
                        string nFechaEntrega = Console.ReadLine();
                        nVentas.Fecha_entrega = Console.ReadLine();
                        break;
                }
            }

            listaVentas.Clear();
            FileStream Archivo;
            StreamReader leer;
            Archivo = new FileStream(nombrearchivoventas, FileMode.Open);
            leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoventas))
            {
                while (leer.EndOfStream == false)
                {
                    string cadena = leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id_ventas == int.Parse(datos[0]))
                    {
                        listaVentas.Add(nVentas);
                    }
                    else
                    {
                        ventas ven = new ventas(int.Parse(datos[0]), int.Parse(datos[1]), int.Parse(datos[2]), datos[3], datos[4], datos[5], int.Parse(datos[6]), int.Parse(datos[7]), int.Parse(datos[8]));
                        listaVentas.Add(nVentas);
                    }
                }
            }
            leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream(nombrearchivoventas, FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (ventas ven in listaVentas)
            {
                Grabar.WriteLine(ven.Id_cliente + ";" + ven.Id_cliente + ";" + ven.Id_vehiculo + ";" + ven.Vehiculo + ";" + ven.Fecha_venta + ";" + ven.Fecha_entrega + ";" + ven.Subtotal + ";" + ven.Iva + ";" + ven.Descuento + ";" + ven.Total);
            }
            Grabar.Close();
            NuevoArchivo.Close();
        }       //hay que chekear
        public void BajaVentas(string nombrearchivoventas)
        {
            int idventa = 0;
            bool bucle = false;
            ventas nVentas = null;
            while (!bucle)
            {
                Console.Clear();
                MostrarDatosVentas();
                int flag = 0;
                Console.WriteLine("INGRESE EL ID DE LA VENTA: ");
                idventa = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaVentas.Count; i++)
                {
                    if (listaVentas[i].Id_venta == idventa)
                    {
                        bucle = true;
                        flag = 1; 
                        listaVentas.Remove(listaVentas[i]);
                        
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }
            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream(nombrearchivoventas, FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (ventas ven in listaVentas)
            {
                    Grabar.WriteLine(ven.Id_cliente + ";" + ven.Id_cliente + ";" + ven.Id_vehiculo + ";" + ven.Vehiculo + ";" + ven.Fecha_venta + ";" + ven.Fecha_entrega + ";" + ven.Subtotal + ";" + ven.Iva + ";" + ven.Descuento + ";" + ven.Total);
            }
            Grabar.Close();
            NuevoArchivo.Close();
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
            
        }



        //METODOS (CRUD) DE LOS CAMIONES (HAY QUE CHEKEAR)
        public void ListarCamiones(string archivoCamiones)
        {
            
                listaCamiones.Clear();
                 listaCamionesDisponible.Clear();
                FileStream Archivo;
                StreamReader Leer;
                Archivo = new FileStream(archivoCamiones, FileMode.Open);
                Leer = new StreamReader(Archivo);
                if (File.Exists(archivoCamiones))
                {
                    while (Leer.EndOfStream == false)
                    {
                        bool caja = false;
                        string cadena = Leer.ReadLine();
                        string[] datos = cadena.Split(';');

                        if (datos[11] == "True")
                        {
                            caja = true;
                        }
                        if (datos[11] == "False")
                        {
                            caja = false;
                        }
                        camiones camiones = new camiones(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10],bool.Parse(datos[11]),datos[12], bool.Parse(datos[13]), double.Parse(datos[14]), int.Parse(datos[15]));
                        listaCamiones.Add(camiones);
                        if (camiones.Dispo == true)
                        {
                        listaCamionesDisponible.Add(camiones);
                        }    
                }
                    
                }
                Archivo.Close();
                Leer.Close();
            
        }
        public void AltaCamiones()
        {
            //camiones autoaux;
            //listaAutosCamionetas.Clear();
            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("camiones.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int idvehiculo = 0, Anio = 0, idmarca = 0, idsegmento = 0, idcombustible = 0, carga_max=0;
            string patente = "", modelo = "", observaciones = "", color = "", marcaFinal = "", segmentoFinal = "", combustibleFinal = "",disponibilidad="";
            long kilometros = 0;
            bool caja=false, dispo=false;
            double preciovta = 0, dimension_caja = 0;




            //COMPROBACION //HACER COMPROBACION DE ID-PATENTE

            if (listaCamiones.Count == 0)
            {
                idvehiculo = 1;
            }
            else
            {
                idvehiculo = listaCamiones[listaCamiones.Count - 1].Id_vehiculo + 1;
            }

            Console.WriteLine("ID: " + idvehiculo);

            Console.WriteLine("INGRESE ANIO: ");
            Anio = int.Parse(Console.ReadLine());

            bool llave = false;
            while (!llave)
            {
                MostrarListaMarcas();
                Console.WriteLine("INGRESE EL ID MARCA");
                string idmarcacadena = Console.ReadLine();
                while (int.TryParse(idmarcacadena, out idmarca) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idmarcacadena = Console.ReadLine();
                }
                foreach (Marca marc in listaMarca)
                {
                    if (idmarca == marc.Id_marca)
                    {
                        marcaFinal = marc.Nombre_marca;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("INGRESE EL MODELO");
            modelo = Console.ReadLine();

            llave = false;
            while (!llave)
            {
                MostrarListaSegmentos();
                Console.WriteLine("INGRESE ID DE SEGMENTO");
                string idsegmentocadena = Console.ReadLine();
                while (int.TryParse(idsegmentocadena, out idsegmento) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idsegmentocadena = Console.ReadLine();
                }
                foreach (Segmento sgmnt in listaSegmentos)
                {
                    if (idsegmento == sgmnt.Id_segmento)
                    {
                        segmentoFinal = sgmnt._Segmento;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            llave = false;
            while (!llave)
            {
                MostrarListaCombustibles();
                Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                string idcombustiblecadena = Console.ReadLine();
                while (int.TryParse(idcombustiblecadena, out idcombustible) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idcombustiblecadena = Console.ReadLine();
                }
                foreach (Combustible cmbstbl in listaCombustibles)
                {
                    if (idcombustible == cmbstbl.Id_combustible)
                    {
                        combustibleFinal = cmbstbl.Tipo_combustible;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }


            Console.WriteLine("INGRESE LA PATENTE: ");
            patente = Console.ReadLine();

            Console.WriteLine("INGRESE OBSERVACION: ");
            observaciones = Console.ReadLine();

            Console.WriteLine("INGRESE COLOR: ");
            color = Console.ReadLine();

            Console.WriteLine("INGRESE EL KILOMETRAJE: ");
            string kilometroscadena = Console.ReadLine();
            while (long.TryParse(kilometroscadena, out kilometros) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                kilometroscadena = Console.ReadLine();
            }

            Console.WriteLine("INGRESE EL PRECIO DE VENTA");
            string preciovtacadena = Console.ReadLine();
            while (double.TryParse(preciovtacadena, out preciovta) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                preciovtacadena = Console.ReadLine();
            }


            bool LlaveCaja = false;
            while (!LlaveCaja)
            {
                Console.WriteLine("EL CAMION POSEE CAJA? (si/no)");
                string respuesta = Console.ReadLine();
                if (respuesta == "si")
                {
                    caja = true;
                    LlaveCaja = true;
                }
                if (respuesta == "no")
                {
                    caja = false;
                    dimension_caja = 0;
                    LlaveCaja = true;
                }
            }

            if (caja==true)
            {
                Console.Clear();
                Console.WriteLine("INGRESE LAS DIMENSIONES DE LA CAJA");
                string dimension_cajacadena = Console.ReadLine();
                while(double.TryParse(dimension_cajacadena, out dimension_caja) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    dimension_cajacadena = Console.ReadLine();
                }
            }

            bool llaveaux=false;

            while (!llaveaux) { 
            Console.WriteLine("INGRESE LA CARGA MAXIMA DEL VEHICULO");
             string carga_maxcadena = Console.ReadLine() ;
                while(int.TryParse(carga_maxcadena, out carga_max) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    carga_maxcadena = Console.ReadLine();
                }
                if (carga_max > 0)
                {
                    llaveaux = true;
                }
                if(carga_max<0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR EN LA CARGA");
                    Console.ReadKey();
                }
            }

            bool key = false;
            while (!key)
            {
                Console.WriteLine("INGRESE LA DISPONIBILIDAD (si/no): ");
                string input = Console.ReadLine();
                disponibilidad = input.ToLower();
                if (disponibilidad == "si")
                {
                    dispo = true;
                    key = true;
                }
                if (disponibilidad == "no")
                {
                    dispo = false;
                    key = true;
                }
                if(key== false) 
                {
                    Console.WriteLine("ERROR!");
                    Console.ReadKey();
                }
            }

            camiones altaVehiculo = new camiones(idvehiculo, patente, kilometros, Anio, marcaFinal, modelo, segmentoFinal, combustibleFinal, preciovta, observaciones, color,dispo,disponibilidad,caja,dimension_caja,carga_max);
            listaCamiones.Add(altaVehiculo);




            foreach (camiones vehiculo in listaCamiones)
            {
                if (vehiculo.Id_vehiculo == idvehiculo)
                {
                    Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color+";"+vehiculo.Dispo+";"+vehiculo.Disponibilidad+";"+vehiculo.Caja_carga+";"+vehiculo.Dimension_caja+";"+vehiculo.Carga_max);
                }
            }
            Grabar.Close();
            Archivo.Close();
        }
        public void BajaCamiones()
        {
            int idauto = 0;
            bool bucle = false;
            camiones nCamion = null;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarListaCamiones();
                Console.WriteLine("INGRESE EL ID DEL VEHICULO: ");
                idauto = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaCamiones.Count; i++)
                {
                    if (listaCamiones[i].Id_vehiculo == idauto)
                    {
                        bucle = true;
                        flag = 1;
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }

                foreach (camiones auto in listaCamiones)
                {
                    if (auto.Id_vehiculo == idauto)
                    {
                        nCamion = auto;
                        nCamion.Dispo = false;
                        nCamion.Disponibilidad = "no";
                    }

                }

            }

            listaCamiones.Clear();
            FileStream ArchivoCAM;
            StreamReader LeerCAM;
            ArchivoCAM = new FileStream("camiones.txt", FileMode.Open);
            LeerCAM = new StreamReader(ArchivoCAM);
            if (File.Exists("camiones.txt"))
            {
                while (LeerCAM.EndOfStream == false)
                {
                    string cadena = LeerCAM.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idauto == int.Parse(datos[0]))
                    {
                        listaCamiones.Add(nCamion);
                    }
                    else
                    {
                        camiones autos = new camiones(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], bool.Parse(datos[13]), double.Parse(datos[14]), int.Parse(datos[15]));
                        listaCamiones.Add(autos);
                    }
                }
            }

            LeerCAM.Close();
            ArchivoCAM.Close();

            FileStream NuevoArchivoCAM;
            StreamWriter GrabarCAM;
            NuevoArchivoCAM = new FileStream("camiones.txt", FileMode.Create);
            GrabarCAM = new StreamWriter(NuevoArchivoCAM);

            foreach (camiones vehiculo in listaCamiones)
            {
                GrabarCAM.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad + ";" + vehiculo.Caja_carga + ";" + vehiculo.Dimension_caja + ";" + vehiculo.Carga_max);
            }

            GrabarCAM.Close();
            NuevoArchivoCAM.Close();
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
       
        }   
        public void ModifcacionesCamiones(string archivocamiones)
        {
            camiones nCamion= null;
            int marca = 0;
            int idauto = 0;
            int opcion;
            bool bucle = false;
            while (!bucle)
            {
                MostrarListaCamiones();
                bool llave = false;
                Console.WriteLine("\nINGRESE EL ID DEL CAMION A MODIFICAR: ");
                string idautocadena = Console.ReadLine();
                while (int.TryParse(idautocadena, out idauto) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idautocadena = Console.ReadLine();
                }
                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (camiones auto in listaCamiones)
                {
                    if (auto.Id_vehiculo == idauto)
                    {
                        nCamion = auto;
                    }
                }

                for (int i = 0; i < listaCamiones.Count; i++)
                {
                    if (listaCamiones[i].Id_vehiculo == idauto)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("2-PATENTE: " + listaCamiones[i].Patente + "\n" + "3-KILOMETROS: " + listaCamiones[i].Kilometros + "\n" + "4-OPCION AÑO: " + listaCamiones[i].Anio + "\n" + "5-MARCA: " + listaCamiones[i].Id_marca + "\n" + "6-MODELO: " + listaCamiones[i].Modelo + "\n" + "7-SEGMENTO: " + listaCamiones[i].Id_segmento + "\n" + "8-COMBUSTIBLE: " + listaCamiones[i].Id_combustible + "\n" + "9-PRECIO VENTA: " + listaCamiones[i].Precio_vta + "\n" + "10-OBSERVACIONES: " + listaCamiones[i].Observaciones + "\n" + "11-COLOR: " + listaCamiones[i].Color + "\n" + "12-CAJA" + listaCamiones[i].Caja_carga+"\n"+"13-DIMENSIONES CAJA" + listaCamiones[i].Dimension_caja+"\n"+"14-CARGA MAXIMA" + listaCamiones[i].Carga_max+"\n"+"15-DISPONIBILIDAD: " + listaCamiones[i].Disponibilidad);
                        marca = i;
                    }
                }
                if (aux == 0)
                {
                    Console.Clear();
                    Console.WriteLine("INEXSISTENTE");
                }
                string opcioncadena = Console.ReadLine();
                while(int.TryParse(opcioncadena, out opcion) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    opcioncadena = Console.ReadLine();
                }
                switch (opcion)
                {
                    case 2:
                        Console.WriteLine("Ingrese la nueva patente: ");
                        string nPatente = Console.ReadLine();
                        nCamion.Patente = nPatente;
                        break;
                    case 3:
                        Console.WriteLine("Ingrese el nuevo kilometraje: ");
                        long nKilometraje = 0;
                        string nKilometrajecadena = Console.ReadLine();
                        while (long.TryParse(nKilometrajecadena, out nKilometraje) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            nKilometrajecadena = Console.ReadLine();
                        }
                        nCamion.Kilometros = nKilometraje;
                        break;
                    case 4:
                        Console.WriteLine("Ingrese el nuevo anio: ");
                        int nAnio=0;
                        string cadenaAnio = Console.ReadLine();
                        while (int.TryParse(cadenaAnio, out nAnio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadenaAnio = Console.ReadLine();
                        }
                        nCamion.Anio = nAnio;
                        break;
                    case 5:
                        Console.Clear();
                        string marcaFinal = " ";
                        int idmarca;
                        bool llave1 = false;
                        while (!llave1)
                        {
                            MostrarListaMarcas();
                            Console.WriteLine("INGRESE EL NUEVO ID MARCA");
                            string idmarcacadena = Console.ReadLine();
                            while (int.TryParse(idmarcacadena, out idmarca) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idmarcacadena = Console.ReadLine();
                            }
                            foreach (Marca marc in listaMarca)
                            {
                                if (idmarca == marc.Id_marca)
                                {
                                    marcaFinal = marc.Nombre_marca;
                                    llave1 = true;
                                }
                            }
                            if (llave1 == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nCamion.Id_marca = marcaFinal;
                        break;
                    case 6:
                        Console.WriteLine("Ingrese el nuevo modelo: ");
                        string nModelo = Console.ReadLine();
                        nCamion.Modelo = nModelo;
                        break;
                    case 7:
                        int idsegmento;
                        string segmentoFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaSegmentos();
                            Console.WriteLine("INGRESE ID DE SEGMENTO");
                            string idsegmentocadena = Console.ReadLine();
                            while (int.TryParse(idsegmentocadena, out idsegmento) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idsegmentocadena = Console.ReadLine();
                            }
                            foreach (Segmento sgmnt in listaSegmentos)
                            {
                                if (idsegmento == sgmnt.Id_segmento)
                                {
                                    segmentoFinal = sgmnt._Segmento;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nCamion.Id_segmento = segmentoFinal;
                        break;
                    case 8:
                        int idcombustible;
                        string combustibleFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaCombustibles();
                            Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                            string idcombustiblecadena = Console.ReadLine();
                            while (int.TryParse(idcombustiblecadena, out idcombustible) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idcombustiblecadena = Console.ReadLine();
                            }
                            foreach (Combustible cmbstbl in listaCombustibles)
                            {
                                if (idcombustible == cmbstbl.Id_combustible)
                                {
                                    combustibleFinal = cmbstbl.Tipo_combustible;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nCamion.Id_combustible = combustibleFinal;
                        break;
                    case 9:
                        Console.WriteLine("Ingrese el nuevo precio: ");
                        int nPrecio;
                        string cadena6 = Console.ReadLine();
                        while (int.TryParse(cadena6, out nPrecio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadena6 = Console.ReadLine();
                        }
                        nCamion.Precio_vta = nPrecio;
                        break;
                    case 10:
                        Console.WriteLine("Ingrese las nuevas observaciones: ");
                        string nObservaciones = Console.ReadLine();
                        nCamion.Observaciones = nObservaciones;
                        break;
                    case 11:
                        Console.WriteLine("Ingrese el nuevo color: ");
                        string nColor = Console.ReadLine();
                        nCamion.Color = nColor;
                        break;
                    case 12:
                        bool LlaveCaja = false;
                        bool caja = false;
                        while (!LlaveCaja)
                        {
                            Console.Clear();
                            Console.WriteLine("MODIFICACION DE CAJA, INGRESE (si/no) ");
                            string respuesta = Console.ReadLine();
                            if (respuesta == "si")
                            {
                                caja = true;
                                LlaveCaja = true;
                            }
                            if (respuesta == "no")
                            {
                                caja = false;
                                LlaveCaja = true;
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("ERROR EN EL INGRESO");
                                Console.ReadKey();
                            }
                        }
                        nCamion.Caja_carga = caja;
                        break;
                    case 13:
                        Console.Clear();
                        double dimension_caja = 0;
                        bool dLlave = false;
                        while (!dLlave)
                        {
                            Console.WriteLine("INGRESE LAS DIMENSIONES DE LA CAJA");
                            dimension_caja = Console.Read();
                            if (dimension_caja > 0)
                            {
                                dLlave = true;
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("ERROR EN EL INGRESO");
                            }
                        }
                        nCamion.Dimension_caja = dimension_caja;
                        break;
                    case 14:
                        bool llaveaux = false;
                        int carga_max = 0;
                        while (!llaveaux)
                        {
                            Console.WriteLine("INGRESE LA CARGA MAXIMA DEL VEHICULO");
                            carga_max = Console.Read();
                            if (carga_max > 0)
                            {
                                llaveaux = true;
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("ERROR EN LA CARGA");
                                Console.ReadKey();
                            }
                        }
                        nCamion.Carga_max = carga_max;
                        break;
                    case 15:
                        int flag = 0;
                        bool key = false;
                        while (!key)
                        {
                            if (nCamion.Disponibilidad == "si")
                            {
                                flag = 1;
                                key = true;
                            }
                            if (nCamion.Disponibilidad == "no")
                            {
                                nCamion.Disponibilidad = "si";
                                nCamion.Dispo = true;
                                key = true;
                            }
                        }
                        if (flag == 1)
                        {
                            nCamion.Disponibilidad = "no";
                            nCamion.Dispo = false;
                        }
                        break;
                }
            }

            listaCamiones.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(archivocamiones, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(archivocamiones))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idauto == int.Parse(datos[0]))
                    {
                        listaCamiones.Add(nCamion);
                    }
                    else
                    {
                        camiones autos = new camiones(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], bool.Parse(datos[13]), double.Parse(datos[14]), int.Parse(datos[15]));
                        listaCamiones.Add(autos);
                    }
                }

            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("camiones.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (camiones vehiculo in listaCamiones)
            {
                Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color+";"+vehiculo.Dispo+";"+vehiculo.Disponibilidad+";"+vehiculo.Caja_carga+";"+vehiculo.Dimension_caja+";"+vehiculo.Carga_max);
            }

            Grabar.Close();
            NuevoArchivo.Close();
        }       
        public void MostrarListaCamiones()
        {
            foreach (camiones vehiculo in listaCamiones)
            {
                vehiculo.MostrarDatos();
            }
        }


        //METODOS (CRUD) DE LAS MOTOS (HAY QUE CHEKEAR)
        
        public void ListarMotos(string archivoMotos)
        {
            listaMotos.Clear();
            listaMotosDisponible.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(archivoMotos, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(archivoMotos))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    motos motos= new motos(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], int.Parse(datos[13]));
                    listaMotos.Add(motos);
                    if (motos.Dispo == true)
                    {
                        listaMotosDisponible.Add(motos);
                    }
                }
            }
            Archivo.Close();
            Leer.Close();
        }
        public void AltaMotos()
        {
      
            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream("motos.txt", FileMode.Append);
            Grabar = new StreamWriter(Archivo);

            int idvehiculo = 0, Anio = 0, idmarca = 0, idsegmento = 0, idcombustible = 0, cilindrada=0;
            string patente = "", modelo = "", observaciones = "", color = "", marcaFinal = "", segmentoFinal = "", combustibleFinal = "",disponibilidad="";
            long kilometros = 0;
            double preciovta = 0;
            bool dispo = false;




            //COMPROBACION //HACER COMPROBACION DE ID-PATENTE

            if (listaMotos.Count == 0)
            {
                idvehiculo = 1;
            }
            else
            {
                idvehiculo = listaMotos[listaMotos.Count - 1].Id_vehiculo + 1;
            }

            Console.WriteLine("ID: " + idvehiculo);
     

            Console.WriteLine("INGRESE ANIO: ");
            Anio = int.Parse(Console.ReadLine());

            bool llave = false;
            while (!llave)
            {
                MostrarListaMarcas();
                Console.WriteLine("INGRESE EL ID MARCA");
                idmarca = int.Parse(Console.ReadLine());
                foreach (Marca marc in listaMarca)
                {
                    if (idmarca == marc.Id_marca)
                    {
                        marcaFinal = marc.Nombre_marca;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("INGRESE EL MODELO");
            modelo = Console.ReadLine();

            llave = false;
            while (!llave)
            {
                MostrarListaSegmentos();
                Console.WriteLine("INGRESE ID DE SEGMENTO");
                string idsegmentocadena = Console.ReadLine();
                while (int.TryParse(idsegmentocadena, out idsegmento) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idsegmentocadena = Console.ReadLine();
                }
                foreach (Segmento sgmnt in listaSegmentos)
                {
                    if (idsegmento == sgmnt.Id_segmento)
                    {
                        segmentoFinal = sgmnt._Segmento;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }

            llave = false;
            while (!llave)
            {
                MostrarListaCombustibles();
                Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                string idcombustiblecadena = Console.ReadLine();
                while (int.TryParse(idcombustiblecadena, out idcombustible) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idcombustiblecadena = Console.ReadLine();
                }
                foreach (Combustible cmbstbl in listaCombustibles)
                {
                    if (idcombustible == cmbstbl.Id_combustible)
                    {
                        combustibleFinal = cmbstbl.Tipo_combustible;
                        llave = true;
                    }
                }
                if (llave == false)
                {
                    Console.Clear();
                    Console.Write("ID ERRONEO");
                    Console.ReadKey();
                }
            }


            Console.WriteLine("INGRESE LA PATENTE: ");
            patente = Console.ReadLine();

            Console.WriteLine("INGRESE OBSERVACION: ");
            observaciones = Console.ReadLine();

            Console.WriteLine("INGRESE COLOR: ");
            color = Console.ReadLine();

            Console.WriteLine("INGRESE EL KILOMETRAJE: ");
            string kilometroscadena = Console.ReadLine();
            while (long.TryParse(kilometroscadena, out kilometros) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                kilometroscadena = Console.ReadLine();
            }

            Console.WriteLine("INGRESE EL PRECIO DE VENTA: ");
            string preciovtacadena = Console.ReadLine();
            while (double.TryParse(preciovtacadena, out preciovta) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                preciovtacadena = Console.ReadLine();
            }

            Console.WriteLine("INGRESE LA CILINDRADA: ");
            string cilindradacadena = Console.ReadLine();
            while (int.TryParse(cilindradacadena, out cilindrada) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                cilindradacadena = Console.ReadLine();
            }

            bool key = false;
            while (!key)
            {
                Console.WriteLine("INGRESE LA DISPONIBILIDAD (si/no): ");
                string input = Console.ReadLine();
                disponibilidad = input.ToLower();
                if (disponibilidad == "si")
                {
                    dispo = true;
                    key = true;
                }
                if (disponibilidad == "no")
                {
                    dispo = false;
                    key = true;
                }
                if (key==false)
                {
                    Console.WriteLine("ERROR!");
                    Console.ReadKey();
                }
            }


            motos altaMoto= new motos(idvehiculo, patente, kilometros, Anio, marcaFinal, modelo, segmentoFinal, combustibleFinal, preciovta, observaciones, color,dispo,disponibilidad,cilindrada);
            listaMotos.Add(altaMoto);




            foreach (motos vehiculo in listaMotos)
            {
                if (vehiculo.Id_vehiculo == idvehiculo)
                {
                    Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color+";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad +";" +vehiculo.Cilindrada);
                }
            }



            Grabar.Close();
            Archivo.Close();
        }   
        public void BajaMotos()
        {
            motos nMoto = null;
            int idvehiculo = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarListaMotos();
                Console.WriteLine("INGRESE EL ID DEL VEHICULO: ");
                idvehiculo = int.Parse(Console.ReadLine());
                for (int i = 0; i < listaMotos.Count; i++)
                {
                    if (listaMotos[i].Id_vehiculo == idvehiculo)
                    {
                        bucle = true;
                        flag = 1;
                       
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }

            foreach (motos auto in listaMotos)
            {
                if (auto.Id_vehiculo == idvehiculo)
                {
                    nMoto = auto;

                    nMoto.Dispo = false;
                    nMoto.Disponibilidad = "no";
                }
            }

            listaMotos.Clear();
            FileStream ArchivoMO;
            StreamReader LeerMO;
            ArchivoMO = new FileStream("motos.txt", FileMode.Open);
            LeerMO = new StreamReader(ArchivoMO);
            if (File.Exists("motos.txt"))
            {
                while (LeerMO.EndOfStream == false)
                {
                    string cadena = LeerMO.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idvehiculo == int.Parse(datos[0]))
                    {
                        listaMotos.Add(nMoto);
                    }
                    else
                    {
                        motos moto = new motos(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], int.Parse(datos[13]));
                        listaMotos.Add(moto);
                    }
                }
            }

            LeerMO.Close();
            ArchivoMO.Close();

            FileStream NuevoArchivoMO;
            StreamWriter GrabarMO;
            NuevoArchivoMO = new FileStream("motos.txt", FileMode.Create);
            GrabarMO = new StreamWriter(NuevoArchivoMO);

            foreach (motos vehiculo in listaMotos)
            {
                GrabarMO.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color + ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad + ";" + vehiculo.Cilindrada);

            }

            GrabarMO.Close();
            NuevoArchivoMO.Close();

            Console.Clear();
            Console.WriteLine("DADO DE BAJA CON EXITO");
            Console.ReadKey();
        
        }
        public void ModificacionesMotos(string archivoMotos)
        {
            motos nMoto = null;
            int marca = 0;
            int idmoto = 0;
            bool bucle = false;
            while (!bucle)
            {
                bool llave = false;
                foreach (motos moto in listaMotos)
                {
                    Console.WriteLine($"ID: {moto.Id_vehiculo} - MOTO: {moto.Id_marca} {moto.Modelo} - PATENTE: {moto.Patente}");
                }
                Console.WriteLine("\nINGRESE EL ID DEL VEHICULO A MODIFICAR: ");
                string idmotocadena = Console.ReadLine();
                while (int.TryParse(idmotocadena, out idmoto) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idmotocadena = Console.ReadLine();
                }
                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (motos moto in listaMotos)
                {
                    if (moto.Id_vehiculo == idmoto)
                    {
                        nMoto = moto;
                    }
                }

                for (int i = 0; i < listaMotos.Count; i++)
                {
                    if (listaMotos[i].Id_vehiculo == idmoto)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("2-PATENTE: " + listaMotos[i].Patente + "\n" + "3-KILOMETROS: " + listaMotos[i].Kilometros + "\n" + "4-OPCION AÑO: " + listaMotos[i].Anio + "\n" + "5-MARCA: " + listaMotos[i].Id_marca + "\n" + "6-MODELO: " + listaMotos[i].Modelo + "\n" + "7-SEGMENTO: " + listaMotos[i].Id_segmento + "\n" + "8-COMBUSTIBLE: " + listaMotos[i].Id_combustible + "\n" + "9-PRECIO VENTA: " + listaMotos[i].Precio_vta + "\n" + "10-OBSERVACIONES: " + listaMotos[i].Observaciones + "\n" + "11-COLOR: " + listaMotos[i].Color+"\n"+"12-CILINDRADA: " + listaMotos[i].Cilindrada+"\n"+"13-DISPONIBILIDAD: " + listaMotos[i].Disponibilidad);
                        marca = i;
                    }
                }
                if (aux == 0)
                {
                    Console.Clear();
                    Console.WriteLine("INEXSISTENTE");
                }
                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 2:
                        Console.WriteLine("Ingrese la nueva patente: ");
                        string nPatente = Console.ReadLine();
                        nMoto.Patente = nPatente;
                        break;
                    case 3:
                        Console.WriteLine("Ingrese el nuevo kilometraje: ");
                        long nKilometraje=0;
                        string kilometroscadena = Console.ReadLine();
                        while (long.TryParse(kilometroscadena, out nKilometraje) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            kilometroscadena = Console.ReadLine();
                        }
                        nMoto.Kilometros = nKilometraje;
                        break;
                    case 4:
                        Console.WriteLine("Ingrese el nuevo anio: ");
                        int nAnio;
                        string cadenaAnio = Console.ReadLine();
                        while (int.TryParse(cadenaAnio, out nAnio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadenaAnio = Console.ReadLine();
                        }
                        nMoto.Anio = nAnio;
                        break;
                    case 5:
                        Console.Clear();
                        string marcaFinal = " ";
                        int idmarca;
                        bool llave1 = false;
                        while (!llave1)
                        {
                            MostrarListaMarcas();
                            Console.WriteLine("INGRESE EL NUEVO ID MARCA");
                            string idmarcacadena = Console.ReadLine();
                            while (int.TryParse(idmarcacadena, out idmarca) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idmarcacadena = Console.ReadLine();
                            }
                            foreach (Marca marc in listaMarca)
                            {
                                if (idmarca == marc.Id_marca)
                                {
                                    marcaFinal = marc.Nombre_marca;
                                    llave1 = true;
                                }
                            }
                            if (llave1 == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nMoto.Id_marca = marcaFinal;
                        break;
                    case 6:
                        Console.WriteLine("Ingrese el nuevo modelo: ");
                        string nModelo = Console.ReadLine();
                        nMoto.Modelo = nModelo;
                        break;
                    case 7:
                        int idsegmento;
                        string segmentoFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaSegmentos();
                            Console.WriteLine("INGRESE ID DE SEGMENTO");
                            string idsegmentocadena = Console.ReadLine();
                            while (int.TryParse(idsegmentocadena, out idsegmento) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idsegmentocadena = Console.ReadLine();
                            }
                            foreach (Segmento sgmnt in listaSegmentos)
                            {
                                if (idsegmento == sgmnt.Id_segmento)
                                {
                                    segmentoFinal = sgmnt._Segmento;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nMoto.Id_segmento = segmentoFinal;
                        break;
                    case 8:
                        int idcombustible;
                        string combustibleFinal = "";
                        llave = false;
                        while (!llave)
                        {
                            MostrarListaCombustibles();
                            Console.WriteLine("INGRESE EL ID DE COMBUSTIBLE");
                            string idcombustiblecadena = Console.ReadLine();
                            while (int.TryParse(idcombustiblecadena, out idcombustible) == false)
                            {
                                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                                idcombustiblecadena = Console.ReadLine();
                            }
                            foreach (Combustible cmbstbl in listaCombustibles)
                            {
                                if (idcombustible == cmbstbl.Id_combustible)
                                {
                                    combustibleFinal = cmbstbl.Tipo_combustible;
                                    llave = true;
                                }
                            }
                            if (llave == false)
                            {
                                Console.Clear();
                                Console.Write("ID ERRONEO");
                                Console.ReadKey();
                            }
                        }
                        nMoto.Id_combustible = combustibleFinal;
                        break;
                    case 9:
                        Console.WriteLine("Ingrese el nuevo precio: ");
                        int nPrecio;
                        string cadena6 = Console.ReadLine();
                        while (int.TryParse(cadena6, out nPrecio) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            cadena6 = Console.ReadLine();
                        }
                        nMoto.Precio_vta = nPrecio;
                        break;
                    case 10:
                        Console.WriteLine("Ingrese las nuevas observaciones: ");
                        string nObservaciones = Console.ReadLine();
                        nMoto.Observaciones = nObservaciones;
                        break;
                    case 11:
                        Console.WriteLine("Ingrese el nuevo color: ");
                        string nColor = Console.ReadLine();
                        nMoto.Color = nColor;
                        break;
                    case 12:
                        Console.WriteLine("Ingrese la nueva cilindrada: ");
                        int nCilindrada;
                        string Cilindradacadena = Console.ReadLine();
                        while (int.TryParse(Cilindradacadena, out nCilindrada) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            Cilindradacadena = Console.ReadLine();
                        }
                        nMoto.Cilindrada = nCilindrada;
                        break;
                    case 13:
                        int flag = 0;
                        bool key = false;
                        while (!key)
                        {
                            if (nMoto.Disponibilidad == "si")
                            {
                                flag = 1;
                                key = true;
                            }
                            if (nMoto.Disponibilidad == "no")
                            {
                                nMoto.Disponibilidad = "si";
                                nMoto.Dispo = true;
                                key = true;
                            }
                        }
                        if (flag == 1)
                        {
                            nMoto.Disponibilidad = "no";
                            nMoto.Dispo = false;
                        }
                        break;
                }
            }

            listaMotos.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(archivoMotos, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(archivoMotos))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (idmoto == int.Parse(datos[0]))
                    {
                        listaMotos.Add(nMoto);
                    }
                    else
                    {
                        motos moto = new motos(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), int.Parse(datos[3]), datos[4], datos[5], datos[6], datos[7], double.Parse(datos[8]), datos[9], datos[10], bool.Parse(datos[11]), datos[12], int.Parse(datos[13]));
                        listaMotos.Add(moto);
                    }
                }

            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream("motos.txt", FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (motos vehiculo in listaMotos)
            {
                Grabar.WriteLine(vehiculo.Id_vehiculo + ";" + vehiculo.Patente + ";" + vehiculo.Kilometros + ";" + vehiculo.Anio + ";" + vehiculo.Id_marca + ";" + vehiculo.Modelo + ";" + vehiculo.Id_segmento + ";" + vehiculo.Id_combustible + ";" + vehiculo.Precio_vta + ";" + vehiculo.Observaciones + ";" + vehiculo.Color+ ";" + vehiculo.Dispo + ";" + vehiculo.Disponibilidad + ";" + +vehiculo.Cilindrada);

            }

            Grabar.Close();
            NuevoArchivo.Close();
        }   
        public void MostrarListaMotos()
        {
            foreach(motos moto in listaMotos)
            {
                moto.MostrarDatos();
            }
        }



        //METODOS (CRUD) DE LOS CLIENTES(HAY QUE CHEKEAR) //falta baja y busqueda
        public void ListarClientes(string nombrearchivoclientes)
        {
            listaClientes.Clear();
            FileStream Archivo;
            StreamReader leer;

            Archivo = new FileStream(nombrearchivoclientes, FileMode.Open);
            leer = new StreamReader(Archivo);

            while (leer.EndOfStream == false)
            {
                string cadena = leer.ReadLine();
                string[] datos = cadena.Split(new char[] { ';' });
                clientes cli = new clientes(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), datos[3], int.Parse(datos[4]), int.Parse(datos[5]), datos[6]);
                listaClientes.Add(cli);
            }
            leer.Close();
            Archivo.Close();
        }//CARGAMOS LISTAS DE CLIENTES
        public void AltaClientes(string nombrearchivoclientes)
        {
            Console.Clear();
            FileStream Archivo;
            StreamWriter Grabar;
            Archivo = new FileStream(nombrearchivoclientes, FileMode.Append);
            Grabar = new StreamWriter(Archivo);
            int id_cliente, cod_localidad, telefono;
            string cliente, direccion, correo;
            long cuit;

            if (listaClientes.Count == 0)
            {
                id_cliente = 1;
            }
            else
            {
                id_cliente = listaClientes[listaClientes.Count - 1].Id_cliente + 1;
            }

            Console.Write("Ingrese el Cliente: ");
            cliente = Console.ReadLine();

            Console.Write("Ingrese el CUIT del cliente: ");
            string Cuitcadena = Console.ReadLine();
            while (long.TryParse(Cuitcadena, out cuit) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                Cuitcadena = Console.ReadLine();
            }

            Console.WriteLine("Ingrese la direccion del cliente: ");
            direccion = Console.ReadLine();

            MostrarListaLocalidades();

            Console.WriteLine("Ingrese el ID de la localidad: ");
            string cod_localidadcadena = Console.ReadLine();
            while (int.TryParse(cod_localidadcadena, out cod_localidad) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                cod_localidadcadena = Console.ReadLine();
            }

            Console.WriteLine("Ingrese el telefono del cliente: ");
            string telefonocadena = Console.ReadLine();
            while (int.TryParse(telefonocadena, out telefono) == false)
            {
                Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                telefonocadena = Console.ReadLine();
            }

            Console.WriteLine("Ingrese el correo del cliente: ");
            correo = Console.ReadLine();

            clientes altaClientes = new clientes(id_cliente, cliente, cuit, direccion, cod_localidad, telefono, correo);
            listaClientes.Add(altaClientes);

            foreach (clientes clie in listaClientes)
            {
                if (id_cliente == clie.Id_cliente)
                {
                    Grabar.WriteLine(clie.Id_cliente + ";" + clie.Cliente + ";" + clie.Cuit + ";" + clie.Direccion + ";" + clie.Id_localidad + ";" + clie.Telefono + ";" + clie.Correo);
                }
            }

            Grabar.Close();
            Archivo.Close();
        }//ALTA DE CLIENTES
        public void MostrarDatosClientes()
        {
            foreach (clientes cli in listaClientes)
            {
                cli.MostrarDatosClientes();
            }
            Console.ReadKey();
        }//MOSTRAMOS LOS DATOS
        public void ModificarClientes(string nombrearchivoclientes)
        {
            clientes nCliente = null;
            int cte;
            int id_cliente = 0;
            bool bucle = false;
            while (!bucle)
            {
                MostrarDatosClientes();
                Console.WriteLine("INGRESE EL ID DEL CLIENTE A MODIFICAR: ");
                string id_clientecadena = Console.ReadLine();
                while (int.TryParse(id_clientecadena, out id_cliente) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    id_clientecadena = Console.ReadLine();
                }
                int aux = 0;
                Console.WriteLine("ESCOJA LA OPCION: ");

                foreach (clientes clie in listaClientes)
                {
                    if (clie.Id_cliente == id_cliente)
                    {
                        nCliente = clie;
                    }
                }

                for (int i = 0; i < listaClientes.Count; i++)
                {
                    if (listaClientes[i].Id_cliente == id_cliente)
                    {
                        bucle = true;
                        aux = 1;

                        Console.WriteLine("1-CLIENTE: " + listaClientes[i].Cliente + "\n" + "2-CUIT: " + listaClientes[i].Cuit + "\n" + "3-DIRECCION " + listaClientes[i].Direccion + "\n" + "4-LOCALIDAD: " + listaClientes[i].Id_localidad + "\n" + "5-TELEFONO: " + listaClientes[i].Telefono + "\n" + "6-CORREO: " + listaClientes[i].Correo);
                        cte = i;
                    }
                }
                if (aux == 0)
                {
                    Console.Clear();
                    Console.WriteLine("INEXSISTENTE");
                }
                int opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese los nuevos datos: ");
                        string nClient = Console.ReadLine();
                        nCliente.Cliente = nClient;
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el nuevo Cuit: ");
                        long nCuit;
                        string nCuitcadena = Console.ReadLine();
                        while (long.TryParse(nCuitcadena, out nCuit) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            nCuitcadena = Console.ReadLine();
                        }
                        nCliente.Cuit = nCuit;
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la nueva direccion: ");
                        string nDireccion = Console.ReadLine();
                        nCliente.Direccion = nDireccion;
                        break;
                    case 4:
                        MostrarListaLocalidades();
                        Console.WriteLine("Ingrese la nueva localidad: ");
                        int nCod_Localidad=0,flag=0;
                        bool llave = false;
                        while (!llave)
                        {
                            string nCod_Localidadcadena = Console.ReadLine();
                        while (int.TryParse(nCod_Localidadcadena, out nCod_Localidad) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            nCod_Localidadcadena = Console.ReadLine();
                        }
                       
                        foreach(Localidades localidad in listaLocalidades)
                        {
                            if (nCod_Localidad == localidad.Id_localidad)
                            {
                                flag = 1;
                                    llave = true;
                            }
                        }
                        }
                        if (flag == 1) { 
                        nCliente.Id_localidad = nCod_Localidad;
                        }
                        break;

                    case 5:
                        Console.WriteLine("Ingrese el nuevo numero de telefono: ");
                        int nTelefono;
                        string nTelefonocadena = Console.ReadLine();
                        while (int.TryParse(nTelefonocadena, out nTelefono) == false)
                        {
                            Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                            nTelefonocadena = Console.ReadLine();
                        }
                        nCliente.Telefono = nTelefono;
                        break;
                    case 6:
                        Console.WriteLine("Ingrese el nuevo correo: ");
                        string nCorreo = Console.ReadLine();
                        nCliente.Correo = nCorreo;
                        break;
                }
            }

            listaClientes.Clear();
            FileStream Archivo;
            StreamReader Leer;
            Archivo = new FileStream(nombrearchivoclientes, FileMode.Open);
            Leer = new StreamReader(Archivo);
            if (File.Exists(nombrearchivoclientes))
            {
                while (Leer.EndOfStream == false)
                {
                    string cadena = Leer.ReadLine();
                    string[] datos = cadena.Split(';');
                    if (id_cliente == int.Parse(datos[0]))
                    {
                        listaClientes.Add(nCliente);
                    }
                    else
                    {
                        clientes cli = new clientes(int.Parse(datos[0]), datos[1], long.Parse(datos[2]), datos[3], int.Parse(datos[4]), int.Parse(datos[5]), datos[6]);
                        listaClientes.Add(cli);
                    }
                }

            }

            Leer.Close();
            Archivo.Close();

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream(nombrearchivoclientes, FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (clientes clie in listaClientes)
            {
                Grabar.WriteLine(clie.Id_cliente + ";" + clie.Cliente + ";" + clie.Cuit + ";" + clie.Direccion + ";" + clie.Id_localidad + ";" + clie.Telefono + ";" + clie.Correo);

            }

            Grabar.Close();
            NuevoArchivo.Close();
        }//MODIFICAR LOS DATOS DE CLIENTES
        public void BajaClientes(string nombrearchivoclientes)
        {
            clientes nCliente = null;
            int idcliente = 0;
            bool bucle = false;
            while (!bucle)
            {
                Console.Clear();
                int flag = 0;
                MostrarDatosClientes();
                Console.WriteLine("INGRESE EL ID DEL CLIENTE: ");

                string idclientecadena = Console.ReadLine();
                while(int.TryParse(idclientecadena, out idcliente) == false)
                {
                    Console.Write("Dato incorrecto, Ingrese nuevamente: ");
                    idclientecadena = Console.ReadLine();
                }

                for (int i = 0; i < listaClientes.Count; i++)
                {
                    if (listaClientes[i].Id_cliente == idcliente)
                    {
                        bucle = true;
                        flag = 1;
                        listaClientes.Remove(listaClientes[i]);
                    }
                }
                if (flag == 0)
                {
                    Console.Clear();
                    Console.WriteLine("ERROR!!!");
                    Console.ReadKey();
                }
            }

            FileStream NuevoArchivo;
            StreamWriter Grabar;
            NuevoArchivo = new FileStream(nombrearchivoclientes, FileMode.Create);
            Grabar = new StreamWriter(NuevoArchivo);

            foreach (clientes clie in listaClientes)
            {
                Grabar.WriteLine(clie.Id_cliente + ";" + clie.Cliente + ";" + clie.Cuit + ";" + clie.Direccion + ";" + clie.Id_localidad + ";" + clie.Telefono + ";" + clie.Correo);

            }

            Grabar.Close();
            NuevoArchivo.Close();
            Console.Clear();
            Console.WriteLine("ELIMINADO CON EXITO");
            Console.ReadKey();
        }


    }
}

    


