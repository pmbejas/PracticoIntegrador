using System;
using System.Collections.Generic;
using System.Text;

namespace PracticoIntegrador
{
    internal class Funciones
    {
        public static void TextoEnColor(string texto, ConsoleColor colorTexto, ConsoleColor colorOriginal)
        {
            Console.ForegroundColor = colorTexto;
            Console.Write(texto);
            Console.ForegroundColor = colorOriginal;
        }
        public static void EsperarTeclaFinal()
        {
            Console.SetCursorPosition(0, Console.CursorTop + 2);
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Programa Finalizado");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ResetColor();
            Console.CursorVisible = false;
            Console.ReadKey();
            Console.CursorVisible = true;
        }

        public static void MostrarTitulo(string titulo, ConsoleColor colorTexto, int linea, bool centrado = true)
        {
            Console.Title = titulo;
            int columna = centrado ? (Console.WindowWidth - titulo.Length) / 2 : 0;
            Console.SetCursorPosition(columna, linea);
            Console.ForegroundColor = colorTexto;
            Console.Write(titulo);
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void EsperarFinalSistema()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            MostrarTitulo("Sistema Finalizado.", ConsoleColor.DarkGreen, (Console.WindowHeight / 2) - 3);
            MostrarTitulo("Gracias por su tiempo", ConsoleColor.DarkGreen, (Console.WindowHeight / 2) - 1);
            MostrarTitulo("Presione cualquier tecla para salir", ConsoleColor.DarkGreen, (Console.WindowHeight / 2) + 1);
            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        public static void TituloRecuadro(string titulo, int filaInicial, ConsoleColor colorTexto, ConsoleColor colorLineas, int ancho, bool centrado = true)
        {
            int fila = filaInicial;
            string lineasRecuadro = new string('-', ancho);
            string espaciosRecuadro = new string(' ', ancho);
            string tituloMenuLinea = $"+{lineasRecuadro}+";
            string tituloMenuEspacios = $"|{espaciosRecuadro}|";
            int columna = centrado ? (Console.WindowWidth - titulo.Length) / 2 : 0;
            Funciones.MostrarTitulo(tituloMenuLinea, colorLineas, fila + 1, centrado);
            Funciones.MostrarTitulo(tituloMenuEspacios, colorLineas, fila + 2, centrado);
            Funciones.MostrarTitulo(tituloMenuLinea, colorLineas, fila + 3, centrado);
            Console.ForegroundColor = colorTexto;
            int columnaTexto = centrado ? (Console.WindowWidth - titulo.Length) / 2 : (tituloMenuLinea.Length - titulo.Length) / 2;
            Console.SetCursorPosition(columnaTexto, fila + 2);
            Console.Write(titulo);
            Console.ForegroundColor = colorTexto;
            Console.SetCursorPosition(columna, fila + 4);
            Console.WriteLine();
        }

        public static int GenerarMenu(OpcionMenu[] listadoOpciones, int columnaInicial, int filaInicial, ConsoleColor colorVineta = ConsoleColor.White, ConsoleColor colorOpcionColor = ConsoleColor.White, bool conMargenes = true)
        {
            void RemarcarOpcion(int opcionElegida, ConsoleColor colorFondo, int anchoTotal)
            {
                Console.BackgroundColor = colorFondo;
                if (conMargenes)
                {
                    string margenes = new string(' ', anchoTotal);
                    Console.SetCursorPosition(columnaInicial, filaInicial + (opcionElegida * 2) - 1);
                    Console.Write(margenes);
                    Console.SetCursorPosition(columnaInicial, filaInicial + (opcionElegida * 2) + 1);
                    Console.Write(margenes);
                }
                Console.SetCursorPosition(columnaInicial, filaInicial + (opcionElegida * 2));
                Funciones.TextoEnColor($"  {listadoOpciones[opcionElegida].Valor}. ", opcionElegida < listadoOpciones.Length - 1 ? colorVineta : colorFondo, Globales.colorTextoMensaje);
                Console.Write(listadoOpciones[opcionElegida].Titulo);
                string espacios = new string(' ', anchoTotal - listadoOpciones[opcionElegida].Titulo.Length - listadoOpciones[opcionElegida].TituloColor.Length - listadoOpciones[opcionElegida].Valor.ToString().Length - 4);
                Funciones.TextoEnColor(listadoOpciones[opcionElegida].TituloColor + espacios, colorOpcionColor, Globales.colorTextoMensaje);
            }

            void MostrarAyuda(int columna, int fila)
            {

                Console.BackgroundColor = ConsoleColor.Black;
                Console.SetCursorPosition(columna, fila);
                Console.ForegroundColor = Globales.colorTextoMensaje;
                Console.WriteLine("+------------------------------------------+");
                Console.SetCursorPosition(columna, fila + 1);
                Console.WriteLine("|                   Ayuda                  |");
                Console.SetCursorPosition(columna, fila + 2);
                Console.WriteLine("+------------------------------------------+");
                Console.SetCursorPosition(columna, fila + 3);
                Console.WriteLine("|                                          |");
                Console.SetCursorPosition(columna, fila + 4);
                Console.Write("|     ");
                Funciones.TextoEnColor("↑ o ↓ para navegar por la opciones", ConsoleColor.Cyan, Globales.colorTextoMensaje);
                Console.WriteLine("   |");
                Console.SetCursorPosition(columna, fila + 5);
                Console.WriteLine("|                                          |");
                Console.SetCursorPosition(columna, fila + 6);
                Console.Write("|     ");
                Funciones.TextoEnColor("Enter para seleccionar la opcion", ConsoleColor.Cyan, Globales.colorTextoMensaje);
                Console.WriteLine("     |");
                Console.SetCursorPosition(columna, fila + 7);
                Console.WriteLine("|                                          |");
                Console.SetCursorPosition(columna, fila + 8);
                Console.Write("|     ");
                Funciones.TextoEnColor("Esc para salir del sistema", ConsoleColor.Cyan, Globales.colorTextoMensaje);
                Console.WriteLine("           |");
                Console.SetCursorPosition(columna, fila + 9);
                Console.WriteLine("|                                          |");
                Console.SetCursorPosition(columna, fila + 10);
                Console.WriteLine("+------------------------------------------+");
                Console.SetCursorPosition(columna, fila + 12);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("     Presione ENTER para Volver al Menú");
                var tecla = Console.ReadKey(true);
                while (tecla.Key != ConsoleKey.Enter)
                {
                    tecla = Console.ReadKey(true);
                }
                for (int i = 0; i <= 12; i++)
                {
                    Console.SetCursorPosition(columna, fila + i);
                    Console.WriteLine("                                            ");
                }

            }

            int opcionElegida = 0;
            Console.SetCursorPosition(columnaInicial, filaInicial);
            int anchoTotal = 0;
            for (int i = 0; i < listadoOpciones.Length; i++)
            {
                Console.SetCursorPosition(columnaInicial, filaInicial + (i * 2));
                Funciones.TextoEnColor($"  {listadoOpciones[i].Valor}. ", i < listadoOpciones.Length - 1 ? colorVineta : ConsoleColor.Black, Globales.colorTextoMensaje);
                Console.Write(listadoOpciones[i].Titulo);
                Funciones.TextoEnColor(listadoOpciones[i].TituloColor, colorOpcionColor, Globales.colorTextoMensaje);
                anchoTotal = Math.Max(anchoTotal, listadoOpciones[i].Valor.ToString().Length + listadoOpciones[i].Titulo.Length + listadoOpciones[i].TituloColor.Length + 6);
            }
            Console.SetCursorPosition(columnaInicial + 4, filaInicial + (listadoOpciones.Length * 2));
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  F1: Ayuda");

            RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
            Console.CursorVisible = false;
            while (true)
            {
                var keyPressed = Console.ReadKey(true);
                if (keyPressed.Key == ConsoleKey.UpArrow)
                {
                    if (opcionElegida > 0)
                    {
                        RemarcarOpcion(opcionElegida, ConsoleColor.Black, anchoTotal);

                        opcionElegida--;

                        RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
                    }
                    else
                    {
                        RemarcarOpcion(opcionElegida, ConsoleColor.Black, anchoTotal);

                        opcionElegida = listadoOpciones.Length - 1;

                        RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
                    }
                }
                else if (keyPressed.Key == ConsoleKey.DownArrow)
                {
                    if (opcionElegida < listadoOpciones.Length - 1)
                    {
                        RemarcarOpcion(opcionElegida, ConsoleColor.Black, anchoTotal);

                        opcionElegida++;

                        RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
                    }
                    else
                    {
                        RemarcarOpcion(opcionElegida, ConsoleColor.Black, anchoTotal);

                        opcionElegida = 0;

                        RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
                    }
                }
                else if (keyPressed.Key == ConsoleKey.Enter)
                {
                    Console.ResetColor();
                    Console.CursorVisible = true;
                    return listadoOpciones[opcionElegida].Valor;
                }
                else if (keyPressed.Key == ConsoleKey.F1)
                {
                    RemarcarOpcion(opcionElegida, ConsoleColor.Black, anchoTotal);
                    MostrarAyuda(Console.WindowWidth - 70, Console.WindowHeight - 20);
                    RemarcarOpcion(opcionElegida, ConsoleColor.DarkGray, anchoTotal);
                }
                else if (keyPressed.Key == ConsoleKey.Escape)
                {
                    Console.ResetColor();
                    return -1;
                }
            }
        }

        
    }
}
