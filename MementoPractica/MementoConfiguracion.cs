namespace MementoPractica
{
    class MementoConfiguracion
    {
        public string PosicionAsiento { get; }
        public string Clima { get; }
        public string PosicionEspejos { get; }
        public string EstacionRadio { get; }

        public MementoConfiguracion(string asiento, string clima, string espejos, string radio)
        {
            PosicionAsiento = asiento;
            Clima = clima;
            PosicionEspejos = espejos;
            EstacionRadio = radio;
        }
    }
}