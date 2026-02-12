using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjemploSingleton.singleton
{
    public class EventlLogget
    {
        //Las funciones staticas son las que llamamos sin una instancia de la clase
        public static EventlLogget _instance;
        private List<string> _evenets;

        public EventlLogget()
        {
            _evenets = new List<string>();
        }

        public static EventlLogget GetInstance()
        {
            if (_instance == null)
            {
                _instance = new EventlLogget()
            }
            return _instance;
        }

        public void LogEvent(string eventMessage)
        {
            string horaDeRegistro =
                DateTime.Now("yyyy-MM-dd HH: mm:ss");
            // DT Verificar la hora de evento
            // Siempre es recomendable seguir un formato estandar para la fecha y hora
            _evenets.Add($"{horaDeRegistro} - {eventMessage}");
        }
        // Lista -> array
        // son iterables
        // for
        // foreach

        public void MostrarLog()
        {
            foreach (var logger in _evenets) {
                Console.WriteLine(logger);
            }
        }
    }
}
