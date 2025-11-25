using System.Collections.Generic;

namespace MementoPractica
{
    class HistorialConfiguraciones
    {
        private Stack<MementoConfiguracion> _historial = new Stack<MementoConfiguracion>();

        public void GuardarEstado(MementoConfiguracion memento)
        {
            _historial.Push(memento);
        }

        public MementoConfiguracion Deshacer()
        {
            return _historial.Count > 0 ? _historial.Pop() : null;
        }

        public bool TieneHistorial()
        {
            return _historial.Count > 0;
        }

        public void LimpiarHistorial()
        {
            _historial.Clear();
        }
    }
}