using Microsoft.Extensions.DependencyInjection;
using TechToysApp.Infra;

namespace TechToysApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ConfigureDI.Configure();
            ApplicationConfiguration.Initialize();

            FormLogin login;
            try
            {
                // Ao abrir o login o banco é conectado (e criado na primeira vez).
                login = ConfigureDI.ServiceProvider.GetRequiredService<FormLogin>();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível conectar ao PostgreSQL.\n\n" +
                    "Confira se o PostgreSQL está rodando e se a conexão em Config/ConfigDB.txt está correta " +
                    "(Host, Port, Username e Password).\n\nDetalhe: " + (ex.InnerException?.Message ?? ex.Message),
                    "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (login.ShowDialog() != DialogResult.OK)
                return;

            Application.Run(new FormPrincipal());
        }
    }
}
