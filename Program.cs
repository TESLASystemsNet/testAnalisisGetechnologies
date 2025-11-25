using System;
using log4net;
using log4net.Config;
using System.Reflection;

namespace Sample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Configuración básica de log4net a consola.
            BasicConfigurator.Configure();

            Console.WriteLine("MonitorUpdaterManagerSample - Demo");
            Console.WriteLine("Uso: <rutaActualizaciones> <rutaInstalacion> <version>");

            if (args.Length != 3)
            {
                Console.WriteLine("Ejemplo:");
                Console.WriteLine("  dotnet run \"/tmp/monitorUpdates\" \"/opt/monitor\" \"1.0.0\""); 
                return;
            }

            string monitorFilesLocation = args[0];
            string installationFolder = args[1];
            string version = args[2];

            MonitorUpdaterManagerSample.UpdateMonitor(monitorFilesLocation, installationFolder, version);

            Console.WriteLine("Proceso de actualización finalizado. Revisa los logs para más detalle.");
        }
    }
}
