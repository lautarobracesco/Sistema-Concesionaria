using ProyectoFinalVehiculos;
using System.IO;
using System;
namespace ProyectoFinalVehiculos
{

    internal class Program
    {
       
        static void Main(string[] args)
        {

            Agencia consecionaria = new Agencia();
            string archivoautoscamionetas = "autoscamionetas.txt";
            string nombrearchivosegmento = "segmentos.txt";
            consecionaria.ListarSegmento(nombrearchivosegmento);
            string nombrearchivomarca = "marcas.txt";
            consecionaria.ListarMarcas(nombrearchivomarca);
            string nombrearchivocombustibles = "combustibles.txt";
            consecionaria.ListarCombustibles(nombrearchivocombustibles);
            string archivocamiones = "camiones.txt";
            string nombrearchivoclientes = "clientes.txt";
            string nombrearchivoLocalidades = "localidades.txt";
            string nombrearchivoMotos = "motos.txt";
            string nombrearchivoprovincia = "provincias.txt";
            string nombrearchivoventas = "ventas.txt";
           
           
            consecionaria.ListarAutosCamioneta(archivoautoscamionetas);
           
            consecionaria.ListarCamiones(archivocamiones);
            consecionaria.ListarClientes(nombrearchivoclientes);
            consecionaria.ListarLocalidades(nombrearchivoLocalidades);
            consecionaria.ListarProvincias(nombrearchivoprovincia);
            consecionaria.ListarMotos(nombrearchivoMotos);
            consecionaria.ListarVentas(nombrearchivoventas);

            string[] menuOpciones = { "Vehiculos", "Clientes", "Ventas", "Configurar Parametros", "Salir" };
            int posicionActual = 0;
            Console.CursorVisible = false;
            bool bucle = true;

            while (bucle)
            {
                Console.Clear();
                MostrarMenuPrincipal(menuOpciones, posicionActual);
                //MostrarSubMenu(posicionActual);

                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (posicionActual == 4) // Salir
                        {
                            Console.WriteLine("\n Saliendo...");
                            bucle = false;
                        }
                        else
                        {
                            // Si no es salir, mostrar el submenú
                            MostrarSubMenuOpciones(posicionActual);
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        posicionActual = Math.Max(0, posicionActual - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        posicionActual = Math.Min(menuOpciones.Length - 1, posicionActual + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }

        }

        static void MostrarMenuPrincipal(string[] opciones, int posicionActual)
        {
            Console.WriteLine("Seleccione una opción con las flechas ↑ y ↓");
            Console.WriteLine("-------------------------------------------");

            for (int i = 0; i < opciones.Length; i++)
            {
                if (posicionActual == i)
                {
                    Console.BackgroundColor = ConsoleColor.Blue;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write(" " + (char)62 + " ");
                }
                else
                {
                    Console.Write("   ");
                }

                Console.WriteLine(opciones[i]);
                Console.ResetColor();
            }
        }
        static void MostrarSubMenuOpciones(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string nombrearchivoclientes = "clientes.txt";
            string nombrearchivoventas = "ventas.txt";
            
            string[] subMenuOpciones;
            int subOpcion = 0;
            switch (opcion)
            {
                case 0:
                    subMenuOpciones = new[] { "AutosCamionetas", "Camiones", "Motos", "Regresar" };
                    break;
                case 1:
                    subMenuOpciones = new[] { "Agregar Cliente", "Quitar Cliente", "Modificar cliente", "Mostrar lista de clientes", "Regresar" };
                    break;
                case 2:
                    subMenuOpciones = new[] { "Realizar Venta", "Quitar Venta", "Modificar Venta", "Mostrar Ventas Realizadas", "Regresar" };
                    break;
                case 3:
                    subMenuOpciones = new[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" };
                    break;
                default:
                    return; // No debería llegar aquí
            }

            int subPosicion = 0;
            bool subBucle = true;

            while (subBucle)
            {
                consecionaria.ListarClientes(nombrearchivoclientes);
                consecionaria.ListarVentas(nombrearchivoventas);
                Console.Clear();
                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion); // Mostrar el menú principal
                Console.WriteLine("\nOpciones:");

                // Mostrar el submenú
                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subPosicion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }



                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:


                        if (subPosicion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = false;
                        }

                        if (opcion == 0)
                        {   //aca los mnenues de lso vehiculos!!

                            if (subPosicion == 0)
                            {
                                Console.WriteLine("DESPLEGAR MENU DE AUTOCAMIONMETA");
                                MenuAutoCamioneta(subPosicion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 1)
                            {
                                Console.WriteLine("DESPLEGAR MENU DE CAMIONES");
                                MenuCamiones(subPosicion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 2)
                            {
                                MenuMotos(subPosicion);
                                Console.ReadKey();
                            }
                        }       //aca los mnenues de lso vehiculos!!
                        if (opcion == 1)  //aca logica del menu de clientes
                        {
                            string archivolocalidades = "localidades.txt";
                            consecionaria.ListarLocalidades(archivolocalidades);
                            consecionaria.ListarClientes(nombrearchivoclientes);
                            if (subPosicion == 0)
                            { 
                                consecionaria.AltaClientes(nombrearchivoclientes);
                                Console.ReadKey();
                            }
                            if (subPosicion == 1)
                            {
                                consecionaria.BajaClientes(nombrearchivoclientes);
                                Console.ReadKey();
                            }
                            if (subPosicion == 2)
                            {
                                consecionaria.ModificarClientes(nombrearchivoclientes);
                                Console.ReadKey();
                            }
                            if (subPosicion == 3)
                            {
                                consecionaria.ListarClientes(nombrearchivoclientes);
                                consecionaria.MostrarDatosClientes();
                            }
                        }    //aca logica del menu de clientes
                        if (opcion == 2)
                        {
                            string nombrearchivoAutocamioneta = "autoscamionetas.txt";
                            string nombrearchivoCamiones = "camiones.txt";
                            string nombrearchivoMotos = "motos.txt";
                            consecionaria.ListarAutosCamioneta(nombrearchivoAutocamioneta);
                            consecionaria.ListarCamiones(nombrearchivoCamiones);
                            consecionaria.ListarMotos(nombrearchivoMotos);
                            consecionaria.ListarVentas(nombrearchivoventas);
                            if (subPosicion == 0)
                            {
                                //Console.WriteLine("AGREGO VENTA");
                                consecionaria.AltaVentas(nombrearchivoventas,nombrearchivoclientes);
                                Console.ReadKey();
                            }
                            if (subPosicion == 1)
                            {
                                consecionaria.ListarVentas(nombrearchivoventas);
                                consecionaria.BajaVentas(nombrearchivoventas);
                                Console.ReadKey();
                                //BAJA DE VENTAS
                            }
                            if (subPosicion == 2)
                            {
                                consecionaria.ModificarVentas(nombrearchivoventas);
                                Console.ReadKey();
                                //MODIFICACION DE VENTAS
                            }
                            if (subPosicion == 3)
                            {
                                consecionaria.MostrarDatosVentas();
                                Console.ReadKey();
                                //MOSTRAR VENTAS
                            }

                        }  //aca logica del menu de VENTAS
                        if (opcion == 3)
                        {
                            if (subPosicion == 0)
                            {
                                Console.WriteLine("ACA VA EL MENU DE PROVINCIAS");
                                MenuProvincias(opcion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 1)
                            {
                                Console.WriteLine("ACA VA EL MENU DE LOCALIDADES");
                                MenuLocalidades(opcion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 2)
                            {
                                Console.WriteLine("ACA VA EL MENU DE MARCAS");
                                MenuMarcas(opcion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 3)
                            {
                                Console.WriteLine("ACA VA EL MENU DE COMBUSTIBLES");
                                MenuCombustibles(opcion);
                                Console.ReadKey();
                            }
                            if (subPosicion == 4)
                            {
                                Console.WriteLine("ACA VA EL MENU DE SEGMENTOS");
                                MenuSegmentos(opcion);
                                Console.ReadKey();
                            }

                        }   //aca la logica de los parametros

                        break;

                    case ConsoleKey.UpArrow:
                        subPosicion = Math.Max(0, subPosicion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subPosicion = Math.Min(subMenuOpciones.Length - 1, subPosicion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void MenuAutoCamioneta(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string archivoautoscamionetas = "autoscamionetas.txt";
            string[] subMenuOpciones = { "Alta Vehiculo", "Baja Vechiculo", "Modificar Vehiculo", "Mostrar Lista de Vehiculos", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                string nombrearchivosegmento = "segmentos.txt";
                consecionaria.ListarSegmento(nombrearchivosegmento);
                string nombrearchivomarca = "marcas.txt";
                consecionaria.ListarMarcas(nombrearchivomarca);
                string nombrearchivocombustibles = "combustibles.txt";
                consecionaria.ListarCombustibles(nombrearchivocombustibles);
                consecionaria.ListarAutosCamioneta(archivoautoscamionetas);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 0); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "AutosCamionetas", "Camiones", "Motos", "Regresar" }, opcion = 0);


                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }
                        if (subOpcion == 0)
                        {
                            //Console.WriteLine("DOY DE ALTA LA CAMIONETA");
                            consecionaria.AltaAutosCamionetas(archivoautoscamionetas);
                            Console.ReadKey();
                            //METODO ALTA AUTOCAMIONETA
                        }
                        if (subOpcion == 1)
                        {
                            //Console.WriteLine("DOY DE BAJA LA CAMIONETA");
                            consecionaria.ListarAutosCamioneta(archivoautoscamionetas);
                            consecionaria.BajaAutosCamionetas();
                            Console.ReadKey();
                            //METODO BAJA AUTOCAMIONETA
                        }
                        if (subOpcion == 2)
                        {
                            //Console.WriteLine("MODIFICO LA CAMIONETA");
                            consecionaria.ModificacionAutosCamionetas(archivoautoscamionetas);
                            Console.ReadKey();
                            //METODO MODIFICAR AUTOCAMIONETA
                        }
                        if (subOpcion == 3)
                        {
                            //Console.WriteLine("MUESTRO TODAS LAS CAMIONETA");
                            consecionaria.ListarAutosCamioneta(archivoautoscamionetas);
                            consecionaria.MostrarListaDeAutosCamionetas();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE AUTOCAMIONETA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }


        }
        static void MenuCamiones(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string archivocamiones = "camiones.txt";
            string[] subMenuOpciones = { "Alta Vehiculo", "Baja Vechiculo", "Modificar Vehiculo", "Mostrar Lista de Vehiculos", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                string nombrearchivosegmento = "segmentos.txt";
                consecionaria.ListarSegmento(nombrearchivosegmento);
                string nombrearchivomarca = "marcas.txt";
                consecionaria.ListarMarcas(nombrearchivomarca);
                string nombrearchivocombustibles = "combustibles.txt";
                consecionaria.ListarCombustibles(nombrearchivocombustibles);
                consecionaria.ListarCamiones(archivocamiones);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 0); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "AutosCamionetas", "Camiones", "Motos", "Regresar" }, opcion = 1);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }
                        if (subOpcion == 0)
                        {
                            //Console.WriteLine("DOY DE ALTA al camion");
                            consecionaria.AltaCamiones();
                            Console.ReadKey();
                            //METODO ALTA AUTOCAMIONETA
                        }
                        if (subOpcion == 1)
                        {
                            //Console.WriteLine("DOY DE BAJA EL CAMION");
                            consecionaria.ListarCamiones(archivocamiones);
                            consecionaria.BajaCamiones();
                            Console.ReadKey();
                            //METODO BAJA AUTOCAMIONETA
                        }
                        if (subOpcion == 2)
                        {
                            //Console.WriteLine("MODIFICO EL CAMION");
                            consecionaria.ListarCamiones(archivocamiones);
                            consecionaria.ModifcacionesCamiones(archivocamiones);
                            Console.ReadKey();
                            //METODO MODIFICAR AUTOCAMIONETA
                        }
                        if (subOpcion == 3)
                        {
                            //Console.WriteLine("MUESTRO TOOS LOS CAMIONES");
                            consecionaria.ListarCamiones(archivocamiones);
                            consecionaria.MostrarListaCamiones();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE AUTOCAMIONETA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }

        }
        static void MenuMotos(int opcion)
        {
            Agencia consencionaria = new Agencia();
            string nombrearchivoMotos = "motos.txt";
            string[] subMenuOpciones = { "Alta Vehiculo", "Baja Vechiculo", "Modificar Vehiculo", "Mostrar Lista de Vehiculos", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                consencionaria.ListarMotos(nombrearchivoMotos);
                string nombrearchivosegmento = "segmentos.txt";
                consencionaria.ListarSegmento(nombrearchivosegmento);
                string nombrearchivomarca = "marcas.txt";
                consencionaria.ListarMarcas(nombrearchivomarca);
                string nombrearchivocombustibles = "combustibles.txt";
                consencionaria.ListarCombustibles(nombrearchivocombustibles);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 0); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "AutosCamionetas", "Camiones", "Motos", "Regresar" }, opcion = 2);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }
                        if (subOpcion == 0)
                        {
                            consencionaria.AltaMotos();
                            Console.ReadKey();
                            //METODO ALTA AUTOCAMIONETA
                        }
                        if (subOpcion == 1)
                        {  
                            consencionaria.ListarMotos(nombrearchivoMotos);
                            consencionaria.BajaMotos();
                            Console.ReadKey();
                            //METODO BAJA AUTOCAMIONETA
                        }
                        if (subOpcion == 2)
                        {
                            consencionaria.ModificacionesMotos(nombrearchivoMotos);
                            Console.ReadKey();
                            //METODO MODIFICAR AUTOCAMIONETA
                        }
                        if (subOpcion == 3)
                        {
                            consencionaria.ListarMotos(nombrearchivoMotos);
                            consencionaria.MostrarListaMotos();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE AUTOCAMIONETA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }

        }
        static void MenuSegmentos(int opcion)
        {
            Agencia consencionaria = new Agencia();
            string nombrearchivosegmento = "segmentos.txt";
            string[] subMenuOpciones = { "Alta Segmento", "Baja Segmento", "Modificar Segmento", "Mostrar Lista de Segmentos", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                consencionaria.ListarSegmento(nombrearchivosegmento);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 3); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" }, opcion = 4);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }

                        if (subOpcion == 0)
                        {
                            consencionaria.AltaSegmentos(nombrearchivosegmento);
                            Console.ReadKey();
                            //METODO ALTA SEGMENTOS
                        }
                        if (subOpcion == 1)
                        {
                            consencionaria.BajaSegmento();
                            Console.ReadKey();
                            //METODO BAJA SEGMENTOS
                        }
                        if (subOpcion == 2)
                        {
                            consencionaria.ModificacionSegmento(nombrearchivosegmento);
                            Console.ReadKey();
                            //METODO MODIFICAR SEGMENTO
                        }
                        if (subOpcion == 3)
                        {
                            consencionaria.MostrarListaSegmentos();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE AUTOCAMIONETA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        } //HECHO
        static void MenuProvincias(int opcion)
        {
            Agencia consencionaria = new Agencia();
            string nombrearchivoprovincia = "provincias.txt";
            string[] subMenuOpciones = { "Alta Provincia", "Baja Provincia", "Modificar Provincia", "Mostrar Lista de Provincias", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {

                consencionaria.ListarProvincias(nombrearchivoprovincia);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 3); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" }, opcion = 0);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }

                        if (subOpcion == 0)
                        {
                            consencionaria.AltaProvincia(nombrearchivoprovincia);
                            Console.ReadKey();
                            //METODO ALTA PROVINCIA
                        }
                        if (subOpcion == 1)
                        {
                            consencionaria.BajaProvincia();
                            Console.ReadKey();
                            //METODO BAJA PROVINCIA
                        }
                        if (subOpcion == 2)
                        {
                            consencionaria.ModificacionProvincia(nombrearchivoprovincia);
                            Console.ReadKey();
                            //METODO MODIFICAR PROVINCIA
                        }
                        if (subOpcion == 3)
                        {
                            consencionaria.MostrarListaProvincias();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE PROVINCIA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void MenuMarcas(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string nombrearchivomarca = "marcas.txt";
            string[] subMenuOpciones = { "Alta Marcas", "Baja Marca", "Modificar Marca", "Mostrar Lista de Marcas", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;

            while (!subBucle)
            {

                consecionaria.ListarMarcas(nombrearchivomarca);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 3); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" }, opcion = 2);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }

                        if (subOpcion == 0)
                        {
                            consecionaria.AltaMarcas(nombrearchivomarca);
                            Console.ReadKey();
                            //METODO ALTA MARCA
                        }
                        if (subOpcion == 1)
                        {
                            consecionaria.BajaMarcas();
                            Console.ReadKey();
                            //METODO BAJA MARCA
                        }
                        if (subOpcion == 2)
                        {
                            consecionaria.ModificacionMarcas(nombrearchivomarca);
                            Console.ReadKey();
                            //METODO MODIFICAR MARCA
                        }
                        if (subOpcion == 3)
                        {
                            consecionaria.MostrarListaMarcas();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE MARCA
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void MenuLocalidades(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string nombrearchivoprovincia = "provincias.txt";
            string nombrearchivoLocalidades = "localidades.txt";
            string[] subMenuOpciones = { "Alta Localidad", "Baja Localidad", "Modificar Localidad", "Mostrar Lista de Localidades", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                consecionaria.ListarProvincias(nombrearchivoprovincia);
                consecionaria.ListarLocalidades(nombrearchivoLocalidades);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 3); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" }, opcion = 1);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }

                        if (subOpcion == 0)
                        {
                            consecionaria.AltaLocalidad(nombrearchivoLocalidades);
                            Console.ReadKey();
                            //METODO ALTA LOCALIDAD
                        }
                        if (subOpcion == 1)
                        {
                            consecionaria.BajaLocalidades(nombrearchivoLocalidades);
                            Console.ReadKey();
                            //METODO BAJA LOCALIDAD
                        }
                        if (subOpcion == 2)
                        {
                            consecionaria.ModificarLocalidad(nombrearchivoLocalidades);
                            Console.ReadKey();
                            //METODO MODIFICAR LOCALIDAD
                        }
                        if (subOpcion == 3)
                        {
                            consecionaria.MostrarListaLocalidades();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE LOCALIDAD
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void MenuCombustibles(int opcion)
        {
            Agencia consecionaria = new Agencia();
            string nombrearchivocombustibles = "combustibles.txt";
            string[] subMenuOpciones = { "Alta combustible", "Baja combustible", "Modificar combustible", "Mostrar Lista de Combustibles", "Regresar" };
            int subOpcion = 0;
            bool subBucle = false;
            while (!subBucle)
            {
                consecionaria.ListarCombustibles(nombrearchivocombustibles);
                Console.Clear();

                MostrarMenuPrincipal(new string[] { "Vehiculos", "Clientes", "Ventas", "Parametros", "Salir" }, opcion = 3); //MOSTRAMOS EL MENU PRINCIPAL

                MostrarMenuPrincipal(new string[] { "Provincias", "Localidades", "Marcas", "Combustibles", "Segmentos", "Regresar" }, opcion = 3);



                Console.WriteLine("-------------------------------------------");


                for (int i = 0; i < subMenuOpciones.Length; i++)
                {
                    if (subOpcion == i)
                    {
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(" " + (char)62 + " ");
                    }
                    else
                    {
                        Console.Write("   ");
                    }

                    Console.WriteLine(subMenuOpciones[i]);
                    Console.ResetColor();
                }


                ConsoleKeyInfo tecla = Console.ReadKey();
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        if (subOpcion == subMenuOpciones.Length - 1) // Regresar
                        {
                            subBucle = true;
                        }

                        if (subOpcion == 0)
                        {
                            consecionaria.AltaCombustible(nombrearchivocombustibles);
                            Console.ReadKey();
                            //METODO ALTA COMBUSTIBLE
                        }
                        if (subOpcion == 1)
                        {
                            consecionaria.BajaCombustible();
                            Console.ReadKey();
                            //METODO BAJA COMBUSTIBLE
                        }
                        if (subOpcion == 2)
                        {
                            consecionaria.ModificacionCombustible(nombrearchivocombustibles);
                            Console.ReadKey();
                            //METODO MODIFICAR COMBUSTIBLE
                        }
                        if (subOpcion == 3)
                        {
                            consecionaria.MostrarListaCombustibles();
                            Console.ReadKey();
                            //METODO MOSTRAR REPORTE COMBUSTIBLE
                        }
                        break;

                    case ConsoleKey.UpArrow:
                        subOpcion = Math.Max(0, subOpcion - 1);
                        break;
                    case ConsoleKey.DownArrow:
                        subOpcion = Math.Min(subMenuOpciones.Length - 1, subOpcion + 1);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }

}
