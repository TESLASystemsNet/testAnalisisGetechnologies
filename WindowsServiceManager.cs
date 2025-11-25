using System;
using log4net;

namespace Sample
{
    public class WindowsServiceManager
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(WindowsServiceManager));

        public WindowsServiceManager()
        {
        }

        // Métodos dummy para que el código compile. Aquí solo se registran mensajes.
        public void StopService(string serviceName)
        {
            Log.Info($"[Dummy] Deteniendo servicio {serviceName} (simulado).");
        }

        public void StartService(string serviceName)
        {
            Log.Info($"[Dummy] Iniciando servicio {serviceName} (simulado).");
        }

        public bool IsInstalled(string serviceName)
        {
            Log.Info($"[Dummy] Verificando si el servicio {serviceName} está instalado (simulado).");
            return false;
        }
    }
}
