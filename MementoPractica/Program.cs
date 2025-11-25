using System;
using System.Collections.Generic;

namespace MementoPractica
{
    internal class Program
    {
        // Definición de perfiles estáticos para la opción 9
        private static MementoConfiguracion PerfilComodo = new MementoConfiguracion("Bajo", "Calido", "Izquierda", "Clasica 99");
        private static MementoConfiguracion PerfilDeportivo = new MementoConfiguracion("Alto", "Frio", "Derecha", "Dance 105");
        private static MementoConfiguracion PerfilInvierno = new MementoConfiguracion("Media", "Muy Calido", "Centro", "Noticias 90");
        private static MementoConfiguracion PerfilVerano = new MementoConfiguracion("Media", "Muy Frio", "Centro", "Pop 103");


        static void Main(string[] args)
        {
            Console.Title = "Memento";

            var vehiculo = new ConfiguracionVehiculo
            {
                PosicionAsiento = PerfilComodo.PosicionAsiento,
                Clima = PerfilComodo.Clima,
                PosicionEspejos = PerfilComodo.PosicionEspejos,
                EstacionRadio = PerfilComodo.EstacionRadio
            };

            var historial = new HistorialConfiguraciones();

            var configuracionPredeterminada = vehiculo.CrearMemento(); // Estado inicial

            string conductorActual = null;

            while (true)
            {
                if (conductorActual == null)
                {
                    Console.WriteLine("\nSelecciona un conductor: [A / B] o escribe 'salir'");
                    var input = Console.ReadLine()?.ToUpper();

                    if (input == "SALIR") break;

                    if (input == "A" || input == "B")
                    {
                        conductorActual = input;
                        Console.WriteLine($"Conductor {conductorActual} activo.");
                    }
                    else
                    {
                        Console.WriteLine("Conductor no válido.");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else
                {
                    // Menú de opciones del vehículo
                    Console.WriteLine($"\nMenú – Conductor {conductorActual}:");
                    Console.WriteLine("1. Ver configuración actual");
                    Console.WriteLine("2. Modificar configuración (y guardar estado previo)");
                    Console.WriteLine("3. Guardar configuración actual al historial");
                    Console.WriteLine("4. Deshacer último cambio");
                    Console.WriteLine("5. Restaurar valores predeterminados (guardado inicial)");
                    Console.WriteLine("6. Cambiar de conductor");
                    Console.WriteLine("7. Salir");

                    // --- Nuevas opciones ---
                    Console.WriteLine("8. Aplicar configuración manual (1, 2, 3, 4...)"); // <--- NUEVA
                    Console.WriteLine("9. Restaurar desde Perfiles (Comodo, Deportivo, etc.)"); // <--- NUEVA
                    // -----------------------

                    Console.Write("Opción: ");
                    var opcion = Console.ReadLine();
                    Console.Clear();

                    switch (opcion)
                    {
                        // Casos 1 a 7 (Sin cambios)
                        // ... (código de los casos 1 al 7 se mantiene) ...

                        case "1":
                            vehiculo.MostrarConfiguracion();
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "2":
                            historial.GuardarEstado(vehiculo.CrearMemento());

                            Console.Write("Nueva posición del asiento: ");
                            vehiculo.PosicionAsiento = Console.ReadLine();

                            Console.Write("Nuevo clima: ");
                            vehiculo.Clima = Console.ReadLine();

                            Console.Write("Nueva posición de los espejos: ");
                            vehiculo.PosicionEspejos = Console.ReadLine();

                            Console.Write("Nueva estación de radio: ");
                            vehiculo.EstacionRadio = Console.ReadLine();

                            Console.WriteLine("Configuración modificada.");
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "3":
                            historial.GuardarEstado(vehiculo.CrearMemento());
                            Console.WriteLine("Configuración guardada en el historial.");
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "4":
                            if (historial.TieneHistorial())
                            {
                                var memento = historial.Deshacer();
                                vehiculo.RestaurarMemento(memento);
                                Console.WriteLine("Configuración restaurada al estado anterior.");
                            }
                            else
                            {
                                Console.WriteLine("No hay configuraciones anteriores para deshacer.");
                            }
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "5":
                            historial.GuardarEstado(vehiculo.CrearMemento());
                            vehiculo.RestaurarMemento(configuracionPredeterminada);
                            Console.WriteLine("Se han restaurado los valores predeterminados.");
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "6":
                            conductorActual = null;
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case "7":
                            return;

                        // --- Lógica de la nueva Opción 8 (Configuración Manual Numérica) ---
                        case "8":
                            // Guardar estado actual
                            historial.GuardarEstado(vehiculo.CrearMemento());

                            Console.WriteLine("--- APLICANDO CONFIGURACIÓN COMPLETAMENTE NEUTRAL ---");

                            // Aplicar valores estándar/defecto
                            vehiculo.PosicionAsiento = "Neutral";
                            vehiculo.Clima = "Neutral";
                            vehiculo.PosicionEspejos = "Neutral";
                            vehiculo.EstacionRadio = "Neutral";

                            Console.WriteLine("Todos los valores han sido establecidos a 'Neutral'.");
                            vehiculo.MostrarConfiguracion();
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        // --- Lógica de la nueva Opción 9 (Restaurar desde Perfiles) ---
                        case "9":
                            Console.WriteLine("\n--- SELECCIÓN DE PERFILES ---");
                            Console.WriteLine("1. Perfil Comodo");
                            Console.WriteLine("2. Perfil Deportivo");
                            Console.WriteLine("3. Perfil Invierno");
                            Console.WriteLine("4. Perfil Verano");
                            Console.Write("Seleccione un perfil (1-4): ");

                            string perfilOpcion = Console.ReadLine();
                            MementoConfiguracion perfilElegido = null;
                            string nombrePerfil = "";

                            switch (perfilOpcion)
                            {
                                case "1":
                                    perfilElegido = PerfilComodo;
                                    nombrePerfil = "Cómodo";
                                    break;
                                case "2":
                                    perfilElegido = PerfilDeportivo;
                                    nombrePerfil = "Deportivo";
                                    break;
                                case "3":
                                    perfilElegido = PerfilInvierno;
                                    nombrePerfil = "Invierno";
                                    break;
                                case "4":
                                    perfilElegido = PerfilVerano;
                                    nombrePerfil = "Verano";
                                    break;
                                default:
                                    Console.WriteLine("Selección de perfil no válida.");
                                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                                    Console.ReadKey();
                                    Console.Clear();
                                    break;
                            }

                            if (perfilElegido != null)
                            {
                                // Guardar estado actual
                                historial.GuardarEstado(vehiculo.CrearMemento());

                                // Restaurar perfil
                                vehiculo.RestaurarMemento(perfilElegido);

                                Console.WriteLine($"--- Perfil {nombrePerfil} restaurado ---");
                                vehiculo.MostrarConfiguracion();
                            }

                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        // ------------------------------------

                        default:
                            Console.WriteLine("Opción no válida.");
                            Console.WriteLine("Presiona cualquier tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                    }
                }
            }
        }
    }
}