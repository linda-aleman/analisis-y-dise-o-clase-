using EjemploSingleton.singleton;

EventlLogget logger = EventlLogget.GetInstance();
logger.LogEvent("Evento 1");
EventlLogget logger2 = EventlLogget.GetInstance();
logger.LogEvent("Canonico 2");
logger2.LogEvent("Canonico 3");
logger.LogEvent("Canonico 4");
logger2.LogEvent("Canonico 5");

logger.MostrarLogs();