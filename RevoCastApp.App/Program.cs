using Microsoft.Extensions.DependencyInjection;
using RevoCastApp.Infra;

namespace RevoCastApp.App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureDI.ConfigureServices();
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}