// Os testes de banco compartilham o mesmo PostgreSQL, então rodam em sequência.
[assembly: DoNotParallelize]

namespace TechToysTest
{
    [TestClass]
    public static class MSTestSettings
    {
        [AssemblyInitialize]
        public static void Inicializar(TestContext context)
        {
            // Precisa ser ligado antes de qualquer uso do Npgsql (igual ao MyDBContext do professor).
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }
    }
}
