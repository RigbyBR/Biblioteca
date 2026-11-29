using BibliotecaApp.Infra;

namespace BibliotecaApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureDI.Configure();
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}