using System;

namespace MementoPractica
{
    class ConfiguracionVehiculo
    {
        public string PosicionAsiento { get; set; }
        public string Clima { get; set; }
        public string PosicionEspejos { get; set; }
        public string EstacionRadio { get; set; }

        public MementoConfiguracion CrearMemento()
        {
            return new MementoConfiguracion(PosicionAsiento, Clima, PosicionEspejos, EstacionRadio);
        }

        public void RestaurarMemento(MementoConfiguracion memento)
        {
            PosicionAsiento = memento.PosicionAsiento;
            Clima = memento.Clima;
            PosicionEspejos = memento.PosicionEspejos;
            EstacionRadio = memento.EstacionRadio;
        }

        public void MostrarConfiguracion()
        {
            Console.WriteLine("\n--- Configuración actual del vehículo ---");
            Console.WriteLine($"Asiento: {PosicionAsiento}");
            Console.WriteLine($"Clima: {Clima}");
            Console.WriteLine($"Espejos: {PosicionEspejos}");
            Console.WriteLine($"Radio: {EstacionRadio}");
        }
    }
}