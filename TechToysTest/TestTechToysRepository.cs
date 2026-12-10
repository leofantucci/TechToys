using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TechToysDomain;

namespace TechToysTest
{
    [TestClass]
    public class TestTechToysRepository
    {
        public partial class MyDBContext : DbContext
        {
            public DbSet<Fornecedor> Fornecedor { get; set; }
            public DbSet<Impressora> Impressora { get; set; }

            public MyDBContext()
            {
                Database.EnsureCreated();
            }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                base.OnConfiguring(optionsBuilder);
                var server = "localhost";
                var port = "5432";
                var username = "postgres";
                var password = "ifsp";
                var database = "TechToysTestRepositoryDB";
                var conStr = $"Host={server};Port={port};Database={database};" +
                             $"Username={username};Password={password}";

                if (!optionsBuilder.IsConfigured)
                {
                    optionsBuilder.UseNpgsql(conStr);
                }
            }
        }

        [TestMethod]
        public void CriarBanco()
        {
            using (var db = new MyDBContext())
            {
                Assert.IsNotNull(db);
            }
        }

        [TestMethod]
        public void InsertFornecedor()
        {
            using (var db = new MyDBContext())
            {
                db.Fornecedor.Add(new Fornecedor { Nome = "Filamentos Brasil", Email = "contato@filamentos.com" });
                db.Fornecedor.Add(new Fornecedor { Nome = "Embalagens SP", Telefone = "(11) 4000-0000" });
                db.SaveChanges();
                Assert.IsTrue(db.Fornecedor.Count() >= 2);
            }
        }

        [TestMethod]
        public void ListarFornecedor()
        {
            using (var db = new MyDBContext())
            {
                foreach (var item in db.Fornecedor)
                {
                    Console.WriteLine(JsonSerializer.Serialize(item));
                }
            }
        }
    }
}
