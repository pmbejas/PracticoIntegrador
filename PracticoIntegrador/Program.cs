using PracticoIntegrador.Datos;

namespace PracticoIntegrador
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motor motorElegido = Motor.PostgreSql;
            bool motorValido = false;

            // 1. Soporte para argumentos por consola (ej. dotnet run postgres)
            if (args.Length > 0)
            {
                string arg = args[0].ToLower();
                if (arg == "postgres") { motorElegido = Motor.PostgreSql; motorValido = true; }
                else if (arg == "sqlserver") { motorElegido = Motor.SqlServer; motorValido = true; }
                else if (arg == "mysql") { motorElegido = Motor.MySql; motorValido = true; }
                else
                {
                    Console.WriteLine("Argumento inválido. Use: postgres | sqlserver | mysql");
                    return;
                }
            }
            else
            {
                int opcionElegida = 0;
                while (opcionElegida != -1)
                {
                    Console.Clear();
                    Funciones.MostrarTitulo(Globales.pieDePagina, ConsoleColor.DarkGray, Console.WindowHeight - 1);
                    Funciones.TituloRecuadro("Menu Seleccion de Motor de Base de Datos", 0, Globales.colorTextoRecuadroTitulo, Globales.colorLineasRecuadroTitulo, 50);
                    
                    

                    OpcionMenu[] opcionesMenu = new OpcionMenu[]
                    {
                    new OpcionMenu { Valor = 0, Titulo = "Motor de Base de Datos: ", TituloColor = "MySQL",
                                     Ejecutar = () => { 
                                        motorElegido = Motor.MySql;
                                        motorValido = true;
                                        }
                                    },
                    new OpcionMenu { Valor = 1, Titulo = "Motor de Base de Datos: ", TituloColor = "PostgreSQL",
                                     Ejecutar = () => {
                                        motorElegido = Motor.PostgreSql;
                                        motorValido = true;
                                        }
                                    },
                    new OpcionMenu { Valor = 2, Titulo = "Motor de Base de Datos: ", TituloColor = "SQL Server",
                        Ejecutar = () => {
                                        motorElegido = Motor.SqlServer;
                                        motorValido = true;
                                        }
                                    },
                    new OpcionMenu { Valor = -1, Titulo = "Salir", TituloColor = "", Ejecutar = () => { } }
                    };

                    opcionElegida = Funciones.GenerarMenu(opcionesMenu, 2, 5, ConsoleColor.DarkYellow, ConsoleColor.DarkCyan, true);

                    if (opcionElegida != -1)
                    {
                        Console.Clear();
                        opcionesMenu[opcionElegida].Ejecutar();
                        if (motorValido)
                        {
                            try
                            {
                                Console.WriteLine("\nIniciando sistema...\n");

                                // Patrón Factory: se pide instancia a la fábrica
                                IAccesoDatos db = FabricaDeMotor.Crear(motorElegido);

                                // Ejecución de los Requisitos Funcionales
                                db.CrearEstructura();
                                db.InsertarDatosPrueba();
                                db.EjecutarOperaciones();
                                db.DemostrarRollback();

                                Console.WriteLine("\n¡Ejecución finalizada con éxito!");
                                Console.ReadKey(true);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"\n[ERROR CRÍTICO]: {ex.Message}");
                            }
                        }
                    }
                    else
                    {
                        Funciones.EsperarFinalSistema();
                    }
                }
            }
        }
    }
}
